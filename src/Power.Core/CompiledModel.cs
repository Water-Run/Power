// Copyright (C) 2026 Power! contributors
// Licensed under GPL-3.0-or-later with the Unity Linking Exception.
// See COPYING.NOTICE, LICENSE, and UNITY-LINKING-EXCEPTION.md in the repository root.

using System.Collections.ObjectModel;

namespace Power.Core;

internal readonly record struct GraphNode(uint Id, Domain Domain, int Index, double Storage, double Initial, double Position);
internal readonly record struct GraphComponent(uint Id, ComponentKind Kind, int A, int B, int Heat, int Index,
    ulong InputChannel, double InitialInput, double P0, double P1, double P2, double P3, int C = -1);
internal readonly record struct OutputBinding(uint ObjectId, Field Field, int Index, bool IsComponent = false);

/// <summary>Immutable, validated topology and solver factors shared by independent simulations.</summary>
public sealed partial class CompiledModel
{
    public const int MaxNodes = 32, MaxComponents = 64, MaxStates = 128, MaxConverters = 8;
    public ulong StepNanoseconds { get; }
    public ulong Fingerprint { get; }
    public int NodeCount => Nodes.Length;
    public int ComponentCount => Components.Length;
    public int StateCount => DynamicCount + ThermalCount + 2 * GasCount + 3 * NodeMixtures.Count(m => m is not null) + Burners.Count(b => b is not null) + ClutchComponents.Length + GearComponents.Length + 4 * ConverterComponents.Length + HydraulicCount + 3 * HydraulicComponents.Length + 4 * PumpComponents.Length + 4 * PressureControllers.Length + 6 * FuelInjectors.Length + 5 * FuelFilms.Length + EquilibriumFilmCount + 9 * LiquidFuelInjectors.Length + 4 * Solenoids.Length + 3 * NeedleDrivers.Length + (HasClosurePrediction ? 5 * NeedleDrivers.Length : 0) + 9 * DctControllers.Length + 16 * AtControllers.Length + 8 * LiquidFeeds.Length + 4 * LiquidTanks.Length + 8 * LiquidReturns.Length + 2 * TankHeadspaces.Length + 3 * EquilibriumTankCount + 2 * FuelVolumes.Length + 5 * FuelLinks.Length + 3 * FuelChambers.Length + 11 * FuelDischarges.Length + 13 * FuelPipes.Length + 3 * CompressibleFuels.Length + 11 * FuelDucts.Length + 4 * CompressibleChambers.Length + 13 * CompressibleNozzles.Length + EquilibriumNozzleCount + 5 * RelaxingFuelCount + 2 * RelaxingDuctCount + RelaxingNozzleCount + ResidenceCellCount;
    public int OutputCount => Outputs.Length;
    public string Fidelity => HasResolvedFuelNozzles ? "resolved_relaxing_fuel_nozzle" : HasRelaxingFuelBoundaries ? "homogeneous_relaxing_fuel_boundaries" : HasRelaxingFuel ? "homogeneous_relaxing_fuel_transport" : HasEquilibriumFuelNozzles ? "equilibrium_compressible_fuel_nozzle_network" : HasCompressibleFuelNozzles ? "frozen_compressible_fuel_nozzle_network" : HasCompressibleFuelChambers ? "shaft_driven_compressible_fuel" : HasEquilibriumFuelDucts ? "equilibrium_compressible_fuel_transport" : CompressibleFuels.Length != 0 ? "compressible_fuel_equilibrium" : HasFuelPipes ? "liquid_inertial_fuel_network" : HasFuelDischarge ? "finite_volume_fuel_discharge_powertrain" : HasFiniteFuelReceivers ? "finite_volume_equilibrium_fuel_receiver" : HasFuelChambers ? "shaft_driven_equilibrium_fuel_pump" : HasEquilibriumFuelNetwork ? "homogeneous_equilibrium_fuel_network" : HasEquilibriumTanks ? "equilibrium_tank_liquid_fuel_powertrain" : HasEquilibriumFuelFilms ? "equilibrium_liquid_fuel_powertrain" : HasTankHeadspaces ? "geometric_tank_liquid_fuel_powertrain" : HasLiquidReturns ? "recirculating_liquid_fuel_powertrain" : HasLiquidTanks ? "finite_tank_liquid_fuel_powertrain" : HasLiquidFeeds ? "pump_fed_liquid_fuel_powertrain" : AtControllers.Length != 0 ? "sampled_hydraulic_at_control" : DctControllers.Length != 0 ? "sampled_dual_clutch_control" : HasClosurePrediction ? (Burners.Any(b => b is not null) ? "closure_compensated_fired_powertrain" : "closure_compensated_liquid_delivery") : HasNeedleInjectors ? (Burners.Any(b => b is not null) ? "needle_actuated_fired_powertrain" : "needle_actuated_liquid_delivery") : HasSolenoids ? "electromagnetic_linear_actuation" : HasTravelStops ? "elastic_translational_contact" : HasLiquidFuelInjectors ? (Burners.Any(b => b is not null) ? "liquid_injected_fired_powertrain" : "finite_liquid_fuel_delivery") : HasFuelFilms ? (Burners.Any(b => b is not null) ? "film_evaporation_fired_powertrain" : "finite_liquid_film_evaporation") : HasFuelInjectors ? (Burners.Any(b => b is not null) ? "metered_fired_powertrain" : "cycle_fuel_metering") : HasGasPistons ? (HasHydraulics ? "gas_accumulator_powertrain" : "linear_gas_actuation") : HasSpoolValves ? "mechanically_regulated_hydraulics" : HasPistons ? "dynamic_piston_powertrain" : HasBatteries ? (HasPressureControllers ? "battery_pressure_control" : "battery_electromechanical") : HasPressureControllers ? "sampled_pressure_control" : HasPumps ? "shaft_driven_hydraulics" : HasHydraulics ? "compliant_hydraulic_powertrain" : HasConverters ? "quasisteady_converter_powertrain" : HasGears ? "constrained_gear_powertrain" : HasClutches ? "hybrid_clutch_powertrain" : Burners.Any(b => b is not null) ? "premixed_wiebe_combustion"
        : HasPremixedGas ? "premixed_gas_transport"
        : HasValveTiming ? "crank_timed_gas_exchange"
        : GasCylinders.Any(c => c is not null) ? "moving_cylinder_gas_exchange"
        : GasCount > 0 ? "finite_volume_gas_exchange"
        : Cylinders.Any(c => c is not null) ? "sealed_adiabatic_gas" : "linear_lumped";
    public string Calibration => "unverified";
    public ReadOnlyCollection<ChannelInfo> Channels { get; }
    internal GraphNode[] Nodes { get; }
    internal GraphComponent[] Components { get; }
    internal int LinearSpringCount { get; }
    internal CylinderPhysics?[] Cylinders { get; }
    internal GasCylinderPhysics?[] GasCylinders { get; }
    internal GasPiston?[] GasPistons { get; }
    internal int[] GasPistonComponents { get; }
    public bool HasGasPistons => GasPistonComponents.Length != 0;
    internal int[] GasCylinderByNode { get; }
    internal bool HasMovingGas { get; }
    internal TimedValve?[] Valves { get; }
    internal bool HasValveTiming { get; }
    internal PremixedGas?[] NodeMixtures { get; }
    internal MassFractions?[] ReservoirFractions { get; }
    internal bool HasPremixedGas { get; }
    internal CompiledInjector[] FuelInjectors { get; }
    internal int[] InjectorByComponent { get; }
    public bool HasFuelInjectors => FuelInjectors.Length != 0;
    internal CompiledFuelFilm[] FuelFilms { get; }
    internal int[] FilmByComponent { get; }
    public bool HasFuelFilms => FuelFilms.Length != 0;
    public int EquilibriumFilmCount { get; }
    public bool HasEquilibriumFuelFilms => EquilibriumFilmCount != 0;
    internal CompiledLiquidInjector[] LiquidFuelInjectors { get; }
    internal int[] LiquidInjectorByComponent { get; }
    public bool HasLiquidFuelInjectors => LiquidFuelInjectors.Length != 0;
    public bool HasNeedleInjectors { get; }
    internal CompiledSolenoid[] Solenoids { get; }
    internal CompiledTravelStop[] TravelStops { get; }
    internal CompiledNeedleDriver[] NeedleDrivers { get; }
    internal int[] SolenoidByComponent { get; }
    internal int[] StopByComponent { get; }
    internal int[] NeedleDriverByComponent { get; }
    public bool HasSolenoids => Solenoids.Length != 0;
    public bool HasTravelStops => TravelStops.Length != 0;
    public bool HasClosurePrediction { get; }
    internal CompiledDctController[] DctControllers { get; }
    internal int[] DctControllerByComponent { get; }
    internal CompiledAtController[] AtControllers { get; }
    internal int[] AtControllerByComponent { get; }
    internal bool[] IntegerInputs { get; }
    internal bool[] CoordinateStates { get; }
    internal Burner?[] Burners { get; }
    internal int[] BurnerByGas { get; }
    internal CylinderCoupling? CylinderCoupling { get; }
    internal GasNetwork? Gas { get; }
    internal OutputBinding[] Outputs { get; }
    internal Dictionary<ulong, int> InputIndices { get; } = [];
    internal double[] InputMinimum { get; }
    internal double[] InputMaximum { get; }
    internal IdealGas?[] NodeGases { get; }
    internal double Dt { get; }
    internal int DynamicCount { get; }
    internal int ThermalCount { get; }
    internal int GasCount { get; }
    internal Factorization Dynamics { get; }
    internal Factorization Thermal { get; }
    internal double[] ConstantForce { get; }
    internal double[] AmbientForce { get; }
    public bool HasClutches => ClutchComponents.Length != 0;
    internal int[] ClutchComponents { get; }
    public bool HasGears => GearComponents.Length != 0;
    internal int[] GearComponents { get; }
    internal GearCoupling? Gears { get; }
    public bool HasConverters => ConverterComponents.Length != 0;
    internal int[] ConverterComponents { get; }
    internal TorqueConverter?[] Converters { get; }
    internal ConverterCoupling? ConverterCoupling { get; }
    public bool HasHydraulics => HydraulicCount > 0;
    public bool HasPumps => PumpComponents.Length != 0;
    internal int[] PumpComponents { get; }
    internal int HydraulicCount { get; }
    internal int[] HydraulicComponents { get; }
    internal HydraulicRestriction?[] HydraulicLaws { get; }
    internal HydraulicActuator?[] HydraulicActuators { get; }
    internal double[,]? DynamicRates { get; }
    internal double[,]? HeatConductance { get; }
    public bool HasPressureControllers => PressureControllers.Length != 0;
    internal CompiledPressureController[] PressureControllers { get; }
    internal HashSet<ulong> ControlledInputs { get; } = [];
    public bool HasBatteries => Batteries.Length != 0;
    internal CompiledBattery[] Batteries { get; }
    internal CompiledBattery?[] BatteryByNode { get; }
    internal int[] ElectricalComponents { get; }
    internal double[,]? ElectricalBaseRates { get; }
    internal double[]? ElectricalBaseForce { get; }
    public bool HasPistons => PistonComponents.Length != 0;
    internal bool HasCoupledHydraulics => HasPumps || HasPistons;
    internal int[] PistonComponents { get; }
    internal HydraulicPiston?[] Pistons { get; }
    internal PistonFriction?[] PistonFriction { get; }
    internal SpoolMetering?[] SpoolValves { get; }
    public bool HasSpoolValves { get; }

    public static CompiledModel Compile(ModelDefinition definition) => new(definition);
    public bool TryGetControlCommand(ulong ownedChannel, out ChannelInfo command)
    {
        ulong channel = 0;
        foreach (var controller in PressureControllers)
            if (controller.TargetChannel == ownedChannel) channel = Components[controller.Component].InputChannel;
        foreach (var driver in NeedleDrivers)
            if (Components[Solenoids[driver.Solenoid].Component].InputChannel == ownedChannel)
                channel = Components[LiquidFuelInjectors[driver.Injector].Component].InputChannel;
        foreach (var controller in DctControllers)
            if (Components[controller.Odd].InputChannel == ownedChannel || Components[controller.Even].InputChannel == ownedChannel ||
                controller.Selectors.Any(i => Components[i].InputChannel == ownedChannel)) channel = Components[controller.Component].InputChannel;
        foreach (var controller in AtControllers)
            if (controller.Routes.Any(r => Components[r.Fill].InputChannel == ownedChannel || Components[r.Drain].InputChannel == ownedChannel)) channel = Components[controller.Component].InputChannel;
        if (channel != 0)
            foreach (var candidate in Channels) if (candidate.Id == channel && candidate.IsInput) { command = candidate; return true; }
        command = default; return false;
    }
    public static bool TryCompile(ModelDefinition definition, out CompiledModel? model, out ModelDiagnostic? diagnostic)
    {
        try { model = Compile(definition); diagnostic = null; return true; }
        catch (ModelCompileException error)
        {
            model = null;
            diagnostic = new(error.Code, error.ObjectId, error.Field, error.Message);
            return false;
        }
        catch (ArgumentNullException error)
        {
            model = null;
            diagnostic = new(DiagnosticCode.Schema, 0, "model", error.Message);
            return false;
        }
    }
    public Simulation CreateSimulation() => new(this);

    /// <summary>Validate one input's channel, finiteness and static range without mutating state.
    /// Simulation submission also checks frame duplicates and state-dependent observables.</summary>
    public SimulationStatus ValidateInput(Scalar input)
    {
        if (!Numeric.Finite(input.Value)) return SimulationStatus.InvalidInput;
        if (!InputIndices.TryGetValue(input.Channel, out int index))
            return ControlledInputs.Contains(input.Channel) ? SimulationStatus.ControlledInput : SimulationStatus.UnknownChannel;
        return input.Value < InputMinimum[index] || input.Value > InputMaximum[index] || IntegerInputs[index] && input.Value != Math.Truncate(input.Value)
            ? SimulationStatus.InvalidInput : SimulationStatus.Ok;
    }

    private static void Require(bool condition, DiagnosticCode code, uint id, string field, string message)
    {
        if (!condition) throw new ModelCompileException(code, id, field, message);
    }

    private static bool SameGas(IdealGas a, IdealGas b) =>
        a.GasConstantJoulePerKilogramKelvin == b.GasConstantJoulePerKilogramKelvin && a.Gamma == b.Gamma;

    internal static double Convert(Quantity q, Unit expected, uint id, string field)
    {
        double scale = 1, divisor = 1;
        if (q.Unit != expected)
        {
            if (q.Unit == Unit.Rpm && expected == Unit.RadianPerSecond) scale = 0.10471975511965977462;
            else if (q.Unit == Unit.Degree && expected == Unit.Radian) scale = 0.01745329251994329577;
            else if (q.Unit == Unit.Millimeter && expected == Unit.Meter) divisor = 1000;
            else if (q.Unit == Unit.SquareMillimeter && expected == Unit.SquareMeter) divisor = 1_000_000;
            else if (q.Unit == Unit.Liter && expected == Unit.CubicMeter) divisor = 1000;
            else if (q.Unit == Unit.Bar && expected == Unit.Pascal) scale = 100_000;
            else if (q.Unit == Unit.AmpereHour && expected == Unit.Coulomb) scale = 3600;
            else throw new ModelCompileException(DiagnosticCode.Unit, id, field, $"Expected {expected}, received {q.Unit}.");
        }
        double value = q.Value * scale / divisor;
        Require(Numeric.Finite(value) && (expected != Unit.None || value == 0), DiagnosticCode.Range,
            id, field, "Value must be finite; unused quantities must be zero/None.");
        return value == 0 ? 0 : value;
    }

    private CompiledModel(ModelDefinition definition)
    {
        if (definition is null) throw new ArgumentNullException(nameof(definition));
        Require(definition.SchemaVersion == 1, DiagnosticCode.Schema, 0, "schema", "Only model schema 1 is supported.");
        Require(definition.Nodes is { Length: > 0 and <= MaxNodes } &&
                definition.Components is { Length: <= MaxComponents }, DiagnosticCode.Capacity,
            0, "counts", "Expected 1..32 nodes and 0..64 components.");
        Require(definition.StepNanoseconds is > 0 and <= 1_000_000_000, DiagnosticCode.Range,
            0, "step_ns", "Fixed step must be 1 ns .. 1 s.");
        StepNanoseconds = definition.StepNanoseconds;
        Dt = StepNanoseconds * 1e-9;
        var ids = new HashSet<uint>();
        var ns = (NodeDefinition[])definition.Nodes!.Clone();
        var cs = (ComponentDefinition[])definition.Components!.Clone();
        Require(ns.All(n => n is not null) && cs.All(c => c is not null), DiagnosticCode.Schema,
            0, "descriptors", "Null descriptors are not allowed.");
        Array.Sort(ns, (a, b) => a.Id.CompareTo(b.Id));
        Array.Sort(cs, (a, b) => a.Id.CompareTo(b.Id));
        ClutchComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind is ComponentKind.Clutch or ComponentKind.HydraulicClutch or ComponentKind.PistonClutch).ToArray();
        GearComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind is ComponentKind.IdealGear or ComponentKind.PlanetaryGear or ComponentKind.DoublePinionPlanetaryGear or ComponentKind.CarrierGear).ToArray();
        ConverterComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind == ComponentKind.TorqueConverter).ToArray();
        Require(ConverterComponents.Length <= MaxConverters, DiagnosticCode.Capacity, 0, "converters", "At most eight torque converters are supported per model.");
        Converters = new TorqueConverter?[cs.Length];
        PumpComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind == ComponentKind.HydraulicPump).ToArray();
        PistonComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind == ComponentKind.HydraulicPiston).ToArray();
        int[] solenoidComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind == ComponentKind.Solenoid).ToArray();
        int[] stopComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind == ComponentKind.TravelStop).ToArray();
        int[] needleDriverComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind == ComponentKind.NeedleDriver).ToArray();
        Solenoids = new CompiledSolenoid[solenoidComponents.Length]; TravelStops = new CompiledTravelStop[stopComponents.Length];
        NeedleDrivers = new CompiledNeedleDriver[needleDriverComponents.Length];
        SolenoidByComponent = new int[cs.Length]; StopByComponent = new int[cs.Length]; NeedleDriverByComponent = new int[cs.Length];
        Array.Fill(SolenoidByComponent, -1); Array.Fill(StopByComponent, -1); Array.Fill(NeedleDriverByComponent, -1);
        HasNeedleInjectors = cs.Any(c => c.LiquidFuelInjector?.Needle is not null);
        HasClosurePrediction = cs.Any(c => c.NeedleDriver?.ClosurePredictionNanoseconds > 0);
        int[] dctControllers = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind == ComponentKind.DualClutchController).ToArray();
        DctControllers = new CompiledDctController[dctControllers.Length]; DctControllerByComponent = new int[cs.Length]; Array.Fill(DctControllerByComponent, -1);
        AtControllers = new CompiledAtController[cs.Count(c => c.Kind == ComponentKind.HydraulicAtController)];
        AtControllerByComponent = new int[cs.Length]; Array.Fill(AtControllerByComponent, -1);
        LiquidFeeds = new CompiledLiquidFeed[cs.Count(c=>c.Kind==ComponentKind.LiquidRailFeed)];
        LiquidTanks = new CompiledLiquidTank[cs.Count(c=>c.Kind==ComponentKind.LiquidFuelTank)];
        TankHeadspaces = new CompiledTankHeadspace[cs.Count(c => c.Kind == ComponentKind.LiquidFuelTank && c.LiquidFuelTank?.Headspace is not null)];
        TankHeadspaceByNode = new int[ns.Length]; Array.Fill(TankHeadspaceByNode, -1);
        HeadspaceByPump = new int[PumpComponents.Length]; Array.Fill(HeadspaceByPump, -1);
        HeadspaceByTank = new int[LiquidTanks.Length]; Array.Fill(HeadspaceByTank, -1);
        LiquidReturns = new CompiledLiquidReturn[cs.Count(c=>c.Kind==ComponentKind.LiquidRailReturn)];
        ReturnByComponent = new int[cs.Length]; Array.Fill(ReturnByComponent,-1);
        ReturnHeatFractions = new double[cs.Length];
        ReturnsByFeed = new int[LiquidFeeds.Length][];
        TankByComponent = new int[cs.Length]; Array.Fill(TankByComponent,-1);
        FeedByInjector = new int[cs.Count(c=>c.Kind==ComponentKind.LiquidFuelInjector)]; Array.Fill(FeedByInjector,-1);
        FeedByComponent = new int[cs.Length]; Array.Fill(FeedByComponent,-1);
        IntegerInputs = new bool[cs.Length];
        SpoolValves = new SpoolMetering?[cs.Length]; HasSpoolValves = cs.Any(c => c.Kind == ComponentKind.HydraulicSpoolValve);
        Pistons = new HydraulicPiston?[cs.Length]; PistonFriction = new PistonFriction?[cs.Length];
        int[] controllerComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind is ComponentKind.PressureController or ComponentKind.PressureDutyController).ToArray();
        PressureControllers = new CompiledPressureController[controllerComponents.Length];
        ElectricalComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind is ComponentKind.BatteryMotor or ComponentKind.ResistiveLoad).ToArray();
        HydraulicComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind is ComponentKind.HydraulicResistance or ComponentKind.HydraulicOrifice or ComponentKind.HydraulicRelief or ComponentKind.HydraulicSpoolValve).ToArray();
        HeadspaceByRestriction = new int[HydraulicComponents.Length]; Array.Fill(HeadspaceByRestriction, -1);
        HydraulicLaws = new HydraulicRestriction?[cs.Length]; HydraulicActuators = new HydraulicActuator?[cs.Length];
        GasCylinders = new GasCylinderPhysics?[cs.Length]; GasPistons = new GasPiston?[cs.Length];
        GasPistonComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind == ComponentKind.GasPiston).ToArray();
        GasCylinderByNode = new int[ns.Length]; Array.Fill(GasCylinderByNode, -1);
        for (int i = 0; i < cs.Length; ++i)
        {
            var c = cs[i];
            Require((c.Kind == ComponentKind.GasCylinder) == (c.MovingCylinder is not null),
                DiagnosticCode.Schema, c.Id, "moving_cylinder", "Moving-cylinder geometry is required only for gas cylinders.");
            Require((c.Kind == ComponentKind.GasPiston) == (c.GasPiston is not null), DiagnosticCode.Schema, c.Id, "gas_piston", "Linear gas geometry applies only to gas piston components.");
            bool linear = c.Kind == ComponentKind.GasPiston;
            if (!linear && c.Kind != ComponentKind.GasCylinder) continue;
            int a = Array.FindIndex(ns, n => n.Id == c.NodeA), b = Array.FindIndex(ns, n => n.Id == c.NodeB);
            Require(a >= 0 && ns[a].Domain == (linear ? Domain.Translational : Domain.Rotational), DiagnosticCode.Connection, c.Id, "node_a", "Moving gas geometry requires its declared rotational crank or translational mass.");
            Require(b >= 0 && ns[b].Domain == Domain.Gas && GasCylinderByNode[b] < 0,
                DiagnosticCode.Connection, c.Id, "node_b", "A gas cylinder requires a gas chamber with exactly one moving-volume owner.");
            Require(ns[b].Storage == default, DiagnosticCode.Schema, ns[b].Id, "storage", "A moving chamber omits storage; its geometry supplies the volume.");
            GasCylinderByNode[b] = i;
            if (linear)
            {
                var geometry = c.GasPiston!;
                double area = Convert(geometry.Area, Unit.SquareMeter, c.Id, "gas_piston.area"), referenceVolume = Convert(geometry.ReferenceVolume, Unit.CubicMeter, c.Id, "gas_piston.reference_volume"),
                    referencePosition = Convert(geometry.ReferencePosition, Unit.Meter, c.Id, "gas_piston.reference_position"), referencePressure = Convert(geometry.ReferencePressure, Unit.Pascal, c.Id, "gas_piston.reference_pressure");
                try { GasPistons[i] = new(area, referenceVolume, referencePosition, referencePressure, geometry.CompressionDirection); }
                catch (ArgumentException error) { throw new ModelCompileException(DiagnosticCode.Range, c.Id, "gas_piston", error.Message); }
            }
            else GasCylinders[i] = new(c.MovingCylinder!, c.Id);
        }
        var initialHeadspaceVolumes = PrepareTankHeadspaces(ns, cs);
        HasMovingGas = GasCylinders.Any(c => c is not null) || HasGasPistons;
        Nodes = new GraphNode[ns.Length];
        BatteryByNode = new CompiledBattery?[ns.Length];
        NodeGases = new IdealGas?[ns.Length]; NodeMixtures = new PremixedGas?[ns.Length];
        int dynamics = 0, thermal = 0, gas = 0, hydraulic = 0, fuel = 0, compressible = 0;
        for (int i = 0; i < ns.Length; ++i)
        {
            var n = ns[i];
            Require(n.Id != 0 && ids.Add(n.Id), DiagnosticCode.Id, n.Id, "id", "IDs must be nonzero and globally unique.");
            Require(n.Domain is Domain.Rotational or Domain.Thermal or Domain.Gas or Domain.Hydraulic or Domain.Battery or Domain.Translational or Domain.Fuel or Domain.CompressibleFuel or Domain.RelaxingFuel,
                DiagnosticCode.Schema, n.Id, "domain", "Unknown domain.");
            Require((n.Domain == Domain.Gas) == (n.Gas is not null), DiagnosticCode.Schema, n.Id, "gas",
                "Gas composition is required only for gas volumes.");
            Require((n.Domain == Domain.Battery) == (n.Battery is not null), DiagnosticCode.Schema, n.Id, "battery", "Battery parameters apply only to battery nodes.");
            Require((n.Domain is Domain.Fuel or Domain.CompressibleFuel or Domain.RelaxingFuel) == (n.Fuel is not null), DiagnosticCode.Schema, n.Id, "fuel", "Fuel properties apply only to equilibrium fuel volumes.");
            bool rotor = n.Domain == Domain.Rotational, slider = n.Domain == Domain.Translational, volume = n.Domain == Domain.Gas, compressibleVolume = n.Domain is Domain.CompressibleFuel or Domain.RelaxingFuel, fuelVolume = n.Domain is Domain.Fuel or Domain.CompressibleFuel or Domain.RelaxingFuel, liquid = n.Domain == Domain.Hydraulic, battery = n.Domain == Domain.Battery;
            Unit storageUnit = slider ? Unit.Kilogram : battery ? Unit.Coulomb : rotor ? Unit.KilogramMeterSquared : volume || fuelVolume ? Unit.CubicMeter : liquid ? Unit.CubicMeterPerPascal : Unit.JoulePerKelvin;
            Unit initialUnit = slider ? Unit.MeterPerSecond : battery ? Unit.Fraction : rotor ? Unit.RadianPerSecond : liquid ? Unit.Pascal : Unit.Kelvin;
            Unit positionUnit = slider ? Unit.Meter : battery ? Unit.Volt : rotor ? Unit.Radian : volume ? Unit.Pascal : fuelVolume ? Unit.Kilogram : Unit.None;
            Require(n.Domain==Domain.RelaxingFuel||n.InitialVaporMassFraction==default,DiagnosticCode.Schema,n.Id,"initial_vapor_mass_fraction","Initial phase quality belongs only to relaxing_fuel nodes.");
            Require(compressibleVolume || n.InitialVelocity == default, DiagnosticCode.Schema, n.Id, "initial_velocity", "Initial fluid velocity applies only to compressible fuel cells.");
            double storage;
            int moving = GasCylinderByNode[i];
            if (moving >= 0)
            {
                var crank = ns[Array.FindIndex(ns, node => node.Id == cs[moving].NodeA)];
                storage = GasPistons[moving] is { } linearGas ? linearGas.VolumeAt(Convert(crank.Position, Unit.Meter, crank.Id, "position"))
                    : GasCylinders[moving]!.GeometryAt(Convert(crank.Position, Unit.Radian, crank.Id, "position")).VolumeCubicMeters;
            }
            else storage = TankHeadspaceByNode[i] >= 0 ? initialHeadspaceVolumes[i] : Convert(n.Storage, storageUnit, n.Id, "storage");
            double initial = Convert(n.Initial, initialUnit, n.Id, "initial");
            double position = Convert(n.Position, positionUnit, n.Id, "position");
            Require(storage > 0, DiagnosticCode.Range, n.Id, "storage", "Storage must be positive.");
            Require(battery ? initial is >= 0 and <= 1 : rotor || slider || (liquid ? initial >= 0 : initial > 0), DiagnosticCode.Range, n.Id, "initial", "Use SOC in [0,1], positive absolute temperature and nonnegative hydraulic gauge pressure.");
            if (volume)
            {
                Require(position > 0, DiagnosticCode.Range, n.Id, "position", "Absolute pressure must be positive.");
                double constant = Convert(n.Gas!.GasConstant, Unit.JoulePerKilogramKelvin, n.Id, "gas.gas_constant");
                try { NodeGases[i] = new(constant, n.Gas.Gamma); }
                catch (ArgumentException error) { throw new ModelCompileException(DiagnosticCode.Range, n.Id, "gas", error.Message); }
                if (n.Gas.Premixed is { } premixed) NodeMixtures[i] = new(premixed, n.Id);
                double mass = position * storage / (constant * initial);
                Require(Numeric.Finite(mass) && mass > 0 && Numeric.Finite(NodeGases[i]!.InternalEnergy(mass, initial)),
                    DiagnosticCode.Range, n.Id, "gas", "Initial gas mass or internal energy exceeds binary64.");
            }
            Nodes[i] = new(n.Id, n.Domain, rotor || slider || battery ? dynamics : volume ? gas : compressibleVolume ? compressible : fuelVolume ? fuel : liquid ? hydraulic : thermal, storage, initial, position);
            if (rotor || slider || battery) dynamics += 2; else if (volume) ++gas; else if (compressibleVolume) ++compressible; else if (fuelVolume) ++fuel; else if (liquid) ++hydraulic; else ++thermal;
        }
        for (int i = 0; i < ns.Length; ++i)
            if (ns[i].Battery is { } battery)
            {
                uint id = ns[i].Id; int heat = Array.FindIndex(ns, n => n.Id == battery.HeatNode);
                Require(battery.HeatNode == 0 || heat >= 0 && ns[heat].Domain == Domain.Thermal, DiagnosticCode.Connection, id, "battery.heat_node", "Battery heat sink must be thermal or zero for external rejection.");
                double empty = Convert(battery.EmptyOpenCircuitVoltage, Unit.Volt, id, "battery.empty_voltage"), full = Convert(battery.FullOpenCircuitVoltage, Unit.Volt, id, "battery.full_voltage"),
                    series = Convert(battery.SeriesResistance, Unit.Ohm, id, "battery.series_resistance"), polarization = Convert(battery.PolarizationResistance, Unit.Ohm, id, "battery.polarization_resistance"), cap = Convert(battery.PolarizationCapacitance, Unit.Farad, id, "battery.polarization_capacitance");
                try { BatteryByNode[i] = new(i, Nodes[i].Index, heat, new(Nodes[i].Storage, empty, full, series, polarization, cap)); }
                catch (ArgumentException error) { throw new ModelCompileException(DiagnosticCode.Range, id, "battery", error.Message); }
            }
        Batteries = BatteryByNode.Where(b => b is not null).Select(b => b!).ToArray();
        CompileFuelVolumes(ns);
        CompileCompressibleFuels(ns);
        HydraulicCount = hydraulic;
        GasCount = gas; HasPremixedGas = NodeMixtures.Any(m => m is not null);
        FiniteFilmByGas = new int[gas]; Array.Fill(FiniteFilmByGas, -1);
        BurnerByGas = new int[gas]; Array.Fill(BurnerByGas, -1);
        int FindNode(uint id) => Array.FindIndex(Nodes, n => n.Id == id);
        Components = new GraphComponent[cs.Length];
        int[] filmComponents = Enumerable.Range(0, cs.Length).Where(i=>cs[i].Kind is ComponentKind.FuelFilm or ComponentKind.FiniteFuelFilm).ToArray();
        FuelFilms=new CompiledFuelFilm[filmComponents.Length];FilmByComponent=new int[cs.Length];Array.Fill(FilmByComponent,-1);
        int[] injectorComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind == ComponentKind.GasFuelInjector).ToArray();
        FuelInjectors = new CompiledInjector[injectorComponents.Length]; InjectorByComponent = new int[cs.Length]; Array.Fill(InjectorByComponent, -1);
        int[] liquidInjectorComponents = Enumerable.Range(0, cs.Length).Where(i => cs[i].Kind == ComponentKind.LiquidFuelInjector).ToArray();
        LiquidFuelInjectors = new CompiledLiquidInjector[liquidInjectorComponents.Length];
        LiquidInjectorByComponent = new int[cs.Length]; Array.Fill(LiquidInjectorByComponent, -1);
        LinearSpringCount = cs.Count(c => c.Kind == ComponentKind.LinearSpring);
        int linearSpringSlot = 0;
        Cylinders = new CylinderPhysics?[cs.Length];
        Valves = new TimedValve?[cs.Length]; Burners = new Burner?[cs.Length];
        ReservoirFractions = new MassFractions?[cs.Length];
        InputMinimum = new double[cs.Length]; InputMaximum = new double[cs.Length];
        Array.Fill(InputMinimum, double.NegativeInfinity); Array.Fill(InputMaximum, double.PositiveInfinity);
        for (int i = 0; i < cs.Length; ++i)
        {
            var c = cs[i];
            Require(c.Id != 0 && ids.Add(c.Id), DiagnosticCode.Id, c.Id, "id", "IDs must be nonzero and globally unique.");
            Require(c.Kind is >= ComponentKind.Shaft and <= ComponentKind.RelaxingFuelNozzle,
                DiagnosticCode.Schema, c.Id, "kind", "Unknown component kind.");
            Require((c.Kind == ComponentKind.SealedCylinder) == (c.Cylinder is not null),
                DiagnosticCode.Schema, c.Id, "cylinder", "Cylinder parameters are required only for sealed cylinders.");
            Require((c.Kind is ComponentKind.FuelChamber or ComponentKind.CompressibleFuelChamber) == (c.FuelChamber is not null), DiagnosticCode.Schema, c.Id, "fuel_chamber", "Moving chamber parameters apply only to fuel chambers.");
            bool feed = c.Kind == ComponentKind.LiquidRailFeed, tank = c.Kind == ComponentKind.LiquidFuelTank, liquidReturn = c.Kind == ComponentKind.LiquidRailReturn;
            Require(liquidReturn==(c.LiquidRailReturn is not null),DiagnosticCode.Schema,c.Id,"liquid_rail_return","Return data applies only to liquid rail return components.");
            Require(tank==(c.LiquidFuelTank is not null),DiagnosticCode.Schema,c.Id,"liquid_fuel_tank","Tank data applies only to finite fuel tank components.");
            Require(feed==(c.LiquidRailFeed is not null),DiagnosticCode.Schema,c.Id,"liquid_rail_feed","Feed data applies only to liquid rail feed components.");
            bool film = c.Kind is ComponentKind.FuelFilm or ComponentKind.FiniteFuelFilm;
            bool discharge = c.Kind == ComponentKind.FuelDischarge;
            bool fuelPipe = c.Kind == ComponentKind.FuelInertialPipe;
            bool relaxingPassage = c.Kind is ComponentKind.RelaxingFuelDuct or ComponentKind.RelaxingFuelNozzle;
            bool fuelDuct = relaxingPassage || c.Kind == ComponentKind.EquilibriumFuelDuct;
            bool compressibleNozzle = c.Kind == ComponentKind.CompressibleFuelNozzle;
            Require(compressibleNozzle == (c.CompressibleNozzle is not null), DiagnosticCode.Schema, c.Id, "compressible_nozzle", "Nozzle parameters apply only to compressible fuel nozzles.");
            Require(fuelDuct == (c.FuelDuct is not null), DiagnosticCode.Schema, c.Id, "fuel_duct", "Use duct properties only on fuel ducts and resolved fuel nozzles.");
            Require(fuelPipe == (c.FuelPipe is not null), DiagnosticCode.Schema, c.Id, "fuel_pipe", "Pipe properties apply only to inertial fuel pipes.");
            Require(discharge == (c.FuelDischarge is not null), DiagnosticCode.Schema, c.Id, "fuel_discharge", "Discharge properties apply only to fuel discharge components.");
            bool liquidInjector = c.Kind == ComponentKind.LiquidFuelInjector;
            bool solenoid = c.Kind == ComponentKind.Solenoid, stop = c.Kind == ComponentKind.TravelStop, needleDriver = c.Kind == ComponentKind.NeedleDriver;
            bool at = c.Kind == ComponentKind.HydraulicAtController;
            Require(at == (c.HydraulicAtController is not null), DiagnosticCode.Schema, c.Id, "at_controller", "AT controller parameters apply only to AT controllers.");
            bool dct = c.Kind == ComponentKind.DualClutchController;
            Require(dct == (c.DualClutchController is not null), DiagnosticCode.Schema, c.Id, "dct_controller", "DCT controller parameters apply only to DCT controllers.");
            Require(solenoid == (c.Solenoid is not null) && stop == (c.TravelStop is not null) && needleDriver == (c.NeedleDriver is not null),
                DiagnosticCode.Schema, c.Id, "actuation", "Solenoid, travel-stop and needle-driver parameters apply only to their component kinds.");
            Require(liquidInjector == (c.LiquidFuelInjector is not null), DiagnosticCode.Schema, c.Id,
                "liquid_fuel_injector", "Liquid supply and timing parameters apply only to liquid fuel injectors.");
            Require(film == (c.FuelFilm is not null),DiagnosticCode.Schema,c.Id,"fuel_film","Liquid film parameters apply only to fuel films.");
            bool combustion = c.Kind == ComponentKind.PremixedCombustion, injector = c.Kind == ComponentKind.GasFuelInjector;
            Require(injector == (c.FuelInjector is not null), DiagnosticCode.Schema, c.Id, "fuel_injector", "Cycle fuel metering parameters apply only to gas fuel injectors.");
            bool pump = c.Kind == ComponentKind.HydraulicPump, relief = c.Kind == ComponentKind.HydraulicRelief;
            bool dutyController = c.Kind == ComponentKind.PressureDutyController;
            bool controller = c.Kind is ComponentKind.PressureController or ComponentKind.PressureDutyController;
            bool batteryMotor = c.Kind == ComponentKind.BatteryMotor, load = c.Kind == ComponentKind.ResistiveLoad;
            Require((c.Kind == ComponentKind.PressureController) == (c.PressureController is not null), DiagnosticCode.Schema, c.Id, "pressure_controller", "Voltage PI parameters apply only to pressure controllers.");
            Require(dutyController == (c.PressureDutyController is not null), DiagnosticCode.Schema, c.Id, "pressure_duty_controller", "Duty PI parameters apply only to pressure duty controllers.");
            Require(pump == (c.HydraulicPump is not null), DiagnosticCode.Schema, c.Id, "hydraulic_pump", "Displacement and inlet apply only to hydraulic pumps.");
            bool spool = c.Kind == ComponentKind.HydraulicSpoolValve;
            Require(spool == (c.SpoolValve is not null), DiagnosticCode.Schema, c.Id, "spool_valve", "Metering geometry applies only to hydraulic spool valves.");
            bool pressureClutch = c.Kind == ComponentKind.HydraulicClutch, pistonClutch = c.Kind == ComponentKind.PistonClutch;
            bool piston = c.Kind == ComponentKind.HydraulicPiston, linearSpring = c.Kind == ComponentKind.LinearSpring;
            Require(piston == (c.HydraulicPiston is not null), DiagnosticCode.Schema, c.Id, "hydraulic_piston", "Piston parameters apply only to hydraulic pistons.");
            Require(pistonClutch == (c.PistonClutch is not null), DiagnosticCode.Schema, c.Id, "piston_clutch", "Contact-friction parameters apply only to piston clutches.");
            bool clutch = c.Kind == ComponentKind.Clutch || pressureClutch || pistonClutch;
            bool liquid = c.Kind is ComponentKind.HydraulicResistance or ComponentKind.HydraulicOrifice or ComponentKind.HydraulicRelief or ComponentKind.HydraulicSpoolValve;
            Require(liquid == (c.HydraulicRestriction is not null), DiagnosticCode.Schema, c.Id, "hydraulic_restriction", "Flow parameters apply only to hydraulic restrictions.");
            Require(pressureClutch == (c.HydraulicClutch is not null), DiagnosticCode.Schema, c.Id, "hydraulic_clutch", "Actuator geometry applies only to hydraulic clutches.");
            bool gear = c.Kind is ComponentKind.IdealGear or ComponentKind.PlanetaryGear or ComponentKind.DoublePinionPlanetaryGear or ComponentKind.CarrierGear;
            bool converter = c.Kind == ComponentKind.TorqueConverter;
            Require(converter == (c.Converter is not null), DiagnosticCode.Schema, c.Id, "converter", "Converter maps are required only for torque-converter components.");
            int carrier = FindNode(c.NodeC);
            Require(c.Kind is ComponentKind.PlanetaryGear or ComponentKind.DoublePinionPlanetaryGear or ComponentKind.CarrierGear ? carrier >= 0 && Nodes[carrier].Domain == Domain.Rotational &&
                c.NodeC != c.NodeA && c.NodeC != c.NodeB : c.NodeC == 0,
                DiagnosticCode.Connection, c.Id, "node_c", "Carrier-relative gears require a distinct rotational carrier; other components omit node_c.");
            Require((c.Kind == ComponentKind.Clutch) == (c.Friction is not null), DiagnosticCode.Schema, c.Id, "friction", "Friction capacities are required only for clutch components.");
            Require(combustion == (c.Combustion is not null), DiagnosticCode.Schema, c.Id, "combustion", "Burn parameters apply only to premixed combustion components.");
            bool orifice = c.Kind == ComponentKind.GasOrifice || injector, wall = c.Kind == ComponentKind.GasHeatLink || film, moving = c.Kind == ComponentKind.GasCylinder, linearGasPiston = c.Kind == ComponentKind.GasPiston;
            Require(c.ValveTiming is null || orifice || discharge, DiagnosticCode.Schema, c.Id, "valve_timing", "Valve timing applies only to gas orifices and fuel discharge nozzles.");
            if (c.ValveTiming is { } timing)
            {
                int crank = FindNode(timing.CrankNode);
                Require(crank >= 0 && Nodes[crank].Domain == Domain.Rotational, DiagnosticCode.Connection, c.Id, "valve_timing.crank_node", "Valve timing requires a rotational crank node.");
                double cycle = Convert(timing.CycleAngle, Unit.Radian, c.Id, "valve_timing.cycle_angle"),
                    open = Convert(timing.OpenAngle, Unit.Radian, c.Id, "valve_timing.open_angle"),
                    duration = Convert(timing.DurationAngle, Unit.Radian, c.Id, "valve_timing.duration_angle");
                try { Valves[i] = new(Nodes[crank].Index, timing.CrankNode, new(cycle, open, duration)); }
                catch (ArgumentException error) { throw new ModelCompileException(DiagnosticCode.Range, c.Id, "valve_timing", error.Message); }
            }
            if (pump)
            {
                carrier = FindNode(c.HydraulicPump!.InletNode);
                Require(c.HydraulicPump.InletNode == 0 || carrier >= 0 && Nodes[carrier].Domain == Domain.Hydraulic && c.HydraulicPump.InletNode != c.NodeB,
                    DiagnosticCode.Connection, c.Id, "hydraulic_pump.inlet_node", "Use a distinct hydraulic inlet node or zero for a pressure reservoir.");
            }
            if (piston)
            {
                carrier = FindNode(c.HydraulicPiston!.BackNode);
                Require(c.HydraulicPiston.BackNode == 0 || carrier >= 0 && Nodes[carrier].Domain == Domain.Hydraulic && c.HydraulicPiston.BackNode != c.NodeB,
                    DiagnosticCode.Connection, c.Id, "hydraulic_piston.back_node", "Use a distinct hydraulic back chamber or zero for a pressure reservoir.");
                Require(!PistonComponents.TakeWhile(index => index != i).Any(index => cs[index].NodeA == c.NodeA), DiagnosticCode.Connection, c.Id, "node_a", "Each hydraulic piston owns a distinct translational slider.");
            }
            bool fuelRestriction = c.Kind is ComponentKind.FuelRestriction or ComponentKind.FuelCheckValve, fuelHeat = c.Kind == ComponentKind.FuelHeatLink;
            bool pair = fuelPipe || fuelRestriction || c.Kind is ComponentKind.Shaft or ComponentKind.LinearSpring or ComponentKind.ThermalLink || orifice || clutch || gear || converter || liquid;
            bool input = at || dct || solenoid || c.Kind is ComponentKind.DcMotor or ComponentKind.TorqueSource or ComponentKind.PressureController or ComponentKind.PressureDutyController or ComponentKind.BatteryMotor or ComponentKind.ForceSource;
            bool relaxingNozzle = compressibleNozzle && Nodes.Any(n => n.Id == c.NodeA && n.Domain == Domain.RelaxingFuel);
            Domain domain = solenoid || stop || linearGasPiston || piston || linearSpring || c.Kind == ComponentKind.ForceSource ? Domain.Translational : c.Kind == ComponentKind.ThermalLink ? Domain.Thermal
                : relaxingPassage || relaxingNozzle ? Domain.RelaxingFuel : fuelDuct || compressibleNozzle ? Domain.CompressibleFuel : fuelPipe || fuelRestriction || fuelHeat || discharge ? Domain.Fuel : orifice || wall || liquidInjector || feed || tank || liquidReturn ? Domain.Gas : liquid || controller ? Domain.Hydraulic : load ? Domain.Battery : Domain.Rotational;
            int a = FindNode(c.NodeA), b = FindNode(c.NodeB), heat = FindNode(c.HeatNode);
            Require(a >= 0 && Nodes[a].Domain == domain, DiagnosticCode.Connection, c.Id, "node_a", "Missing node or wrong domain.");
            Require(fuelDuct || compressibleNozzle ? b >= 0 && b != a && Nodes[b].Domain == domain : discharge ? b >= 0 && Nodes[b].Domain == Domain.Gas : c.Kind == ComponentKind.CompressibleFuelChamber ? b >= 0 && Nodes[b].Domain is Domain.CompressibleFuel or Domain.RelaxingFuel : c.Kind == ComponentKind.FuelChamber ? b >= 0 && Nodes[b].Domain == Domain.Fuel : piston ? b >= 0 && Nodes[b].Domain == Domain.Hydraulic : batteryMotor ? b >= 0 && Nodes[b].Domain == Domain.Battery : pump ? b >= 0 && Nodes[b].Domain == Domain.Hydraulic : moving || linearGasPiston || combustion ? b >= 0 && Nodes[b].Domain == Domain.Gas
                         : gear || converter ? b >= 0 && b != a && Nodes[b].Domain == Domain.Rotational
                         : fuelPipe || fuelRestriction ? b >= 0 && b != a && Nodes[b].Domain == Domain.Fuel
                         : wall || fuelHeat ? b >= 0 && Nodes[b].Domain == Domain.Thermal
                         : c.NodeB == 0 || (pair && b >= 0 && b != a && Nodes[b].Domain == domain),
                DiagnosticCode.Connection, c.Id, "node_b",
                wall ? "A gas heat link requires a thermal node." : "Expected a distinct node of the matching domain.");
            Require(c.HeatNode == 0 || (c.Kind is ComponentKind.Solenoid or ComponentKind.Shaft or ComponentKind.LinearSpring or ComponentKind.PistonClutch or ComponentKind.DcMotor or ComponentKind.BatteryMotor or ComponentKind.ResistiveLoad or ComponentKind.Clutch or ComponentKind.TorqueConverter or ComponentKind.HydraulicClutch or ComponentKind.HydraulicResistance or ComponentKind.HydraulicOrifice or ComponentKind.HydraulicRelief or ComponentKind.HydraulicSpoolValve or ComponentKind.FuelInertialPipe or ComponentKind.EquilibriumFuelDuct or ComponentKind.CompressibleFuelNozzle or ComponentKind.RelaxingFuelDuct or ComponentKind.RelaxingFuelNozzle &&
                    heat >= 0 && Nodes[heat].Domain == Domain.Thermal),
                DiagnosticCode.Connection, c.Id, "heat_node", "Loss sinks must be thermal nodes.");
            bool channelled = at || liquidInjector || injector || input || ((compressibleNozzle || discharge || fuelRestriction || load || orifice || combustion || (clutch && !pressureClutch && !pistonClutch) || (liquid && !relief && !spool)) && c.InputChannel != 0);
            Require(channelled ? c.InputChannel > 0 && c.InputChannel < 0x8000000000000000UL && !InputIndices.ContainsKey(c.InputChannel)
                               : c.InputChannel == 0, DiagnosticCode.Channel, c.Id, "input_channel", "Invalid or duplicate input channel.");
            double initial = Convert(c.InitialInput, dct || at ? Unit.StateCode : injector || liquidInjector ? Unit.Kilogram : input ? (c.Kind == ComponentKind.ForceSource ? Unit.Newton : controller ? Unit.Pascal : batteryMotor ? Unit.Fraction : solenoid || c.Kind == ComponentKind.DcMotor ? Unit.Volt : Unit.NewtonMeter)
                : compressibleNozzle || discharge || fuelRestriction || load || orifice || combustion || (clutch && !pressureClutch && !pistonClutch) || (liquid && !relief && !spool) ? Unit.Fraction : Unit.None, c.Id, "initial_input");
            Require(c.DischargeCoefficient == 1 || orifice || liquidInjector || discharge, DiagnosticCode.Schema, c.Id, "discharge_coefficient",
                "A discharge coefficient applies only to a gas orifice.");
            bool reservoirMixture = orifice && b < 0 && NodeMixtures[a] is not null;
            Require(!injector || b >= 0, DiagnosticCode.Connection, c.Id, "node_b", "A gas fuel injector requires a finite receiver; no reservoir endpoint is allowed.");
            Require(reservoirMixture == (c.ReservoirFractions is not null), DiagnosticCode.Schema, c.Id, "reservoir_fractions",
                "Explicit reservoir fractions are required only for a premixed reservoir boundary.");
            if (reservoirMixture) ReservoirFractions[i] = PremixedGas.ValidateFractions(c.ReservoirFractions, c.Id, "reservoir_fractions");
            double p0 = 0, p1 = 0, p2 = 0, p3 = 0;
            int state = -1;
            switch (c.Kind)
            {
                case ComponentKind.CompressibleFuelNozzle:
                    Require(c.HeatNode != 0 && heat >= 0 && c.NodeC == 0 && c.Ratio == 1 && c.Stiffness == default && c.Damping == default && c.RestAngle == default && c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default && c.Conductance == default && c.AmbientTemperature == default && c.Area == default && c.ReservoirPressure == default && initial is >=0 and <=1,
                        DiagnosticCode.Schema,c.Id,"compressible_nozzle","Use distinct finite compressible reservoirs, finite thermal wall, explicit nozzle properties and opening in [0,1].");
                    InputMinimum[i]=0;InputMaximum[i]=1;break;
                case ComponentKind.FuelDischarge:
                    p0 = Convert(c.Area, Unit.SquareMeter, c.Id, "fuel_discharge.area"); p1 = c.DischargeCoefficient;
                    Require(p0 > 0 && Numeric.Finite(p1) && p1 > 0 && p1 <= 1 && initial is >= 0 and <= 1,
                        DiagnosticCode.Range, c.Id, "fuel_discharge", "Use positive area, effective-area coefficient in (0,1] and opening in [0,1].");
                    Require(c.Ratio == 1 && c.NodeC == 0 && c.HeatNode == 0 && c.Stiffness == default && c.Damping == default && c.RestAngle == default && c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default && c.Conductance == default && c.ReservoirPressure == default && c.AmbientTemperature == default,
                        DiagnosticCode.Schema, c.Id, "fuel_discharge", "Use finite source/receiver ports, frozen transit, a film wall and explicit nozzle/needle properties.");
                    InputMinimum[i] = 0; InputMaximum[i] = 1;
                    break;
                case ComponentKind.RelaxingFuelNozzle:
                case ComponentKind.RelaxingFuelDuct:
                case ComponentKind.EquilibriumFuelDuct:
                case ComponentKind.FuelInertialPipe:
                    Require(c.HeatNode != 0 && heat >= 0 && c.InputChannel == 0 && c.InitialInput == default && c.Ratio == 1 && c.Stiffness == default && c.Damping == default && c.RestAngle == default && c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default && c.Conductance == default && c.AmbientTemperature == default && c.Area == default && c.ReservoirPressure == default, DiagnosticCode.Schema, c.Id, "fuel_pipe", "Use finite fuel ports, a finite thermal loss wall and explicit pipe properties; no opening command is supported.");
                    break;
                case ComponentKind.CompressibleFuelChamber:
                case ComponentKind.FuelChamber:
                    Require(c.NodeB != 0 && c.InputChannel == 0 && c.InitialInput == default && c.HeatNode == 0 && c.Ratio == 1 && c.Stiffness == default && c.Damping == default && c.RestAngle == default &&
                        c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default && c.Conductance == default && c.AmbientTemperature == default && c.Area == default && c.ReservoirPressure == default,
                        DiagnosticCode.Schema, c.Id, "fuel_chamber", "A moving fuel chamber accepts a shaft, a finite fuel volume and explicit geometry only.");
                    break;
                case ComponentKind.FuelCheckValve:
                case ComponentKind.FuelRestriction:
                case ComponentKind.FuelHeatLink:
                    p0 = Convert(c.Conductance, fuelRestriction ? Unit.CubicMeterPerSecondPascal : Unit.WattPerKelvin, c.Id, "conductance");
                    Require(p0 >= 0 && (!fuelRestriction || p0 > 0) && (!fuelRestriction || initial is >= 0 and <= 1), DiagnosticCode.Range, c.Id, "conductance", "Use positive fuel-flow conductance, nonnegative heat conductance and opening in [0,1].");
                    Require(c.HeatNode == 0 && c.Ratio == 1 && c.Stiffness == default && c.Damping == default && c.RestAngle == default &&
                        c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default && c.AmbientTemperature == default &&
                        c.Area == default && c.ReservoirPressure == default && (!fuelHeat || c.InitialInput == default), DiagnosticCode.Schema, c.Id, "fuel_link", "Fuel links accept finite ports, conductance and optional restriction opening only.");
                    if (fuelRestriction) { InputMinimum[i] = 0; InputMaximum[i] = 1; }
                    break;
                case ComponentKind.LiquidRailReturn:
                case ComponentKind.LiquidFuelTank:
                case ComponentKind.LiquidRailFeed:
                    Require(Nodes[a].Domain==Domain.Gas&&c.NodeB==0&&c.InputChannel==0&&c.HeatNode==0&&c.InitialInput==default&&c.Ratio==1&&
                        c.Stiffness==default&&c.Damping==default&&c.RestAngle==default&&c.Resistance==default&&c.Inductance==default&&c.Coupling==default&&c.InitialCurrent==default&&c.Conductance==default&&c.AmbientTemperature==default,
                        DiagnosticCode.Schema,c.Id,"liquid_rail_feed","A feed accepts only its gas receiver and explicit boundary/pump links.");
                    break;
                case ComponentKind.HydraulicAtController:
                    Require(initial >= -1 && initial <= 4 && initial == Math.Truncate(initial), DiagnosticCode.Range, c.Id, "initial_input", "Requested range is an integer in [-1,4]; zero is neutral.");
                    IntegerInputs[i] = true; InputMinimum[i] = -1; InputMaximum[i] = 4;
                    goto case ComponentKind.NeedleDriver;
                case ComponentKind.DualClutchController:
                    Require(initial >= -1 && initial <= 7 && initial == Math.Truncate(initial), DiagnosticCode.Range, c.Id, "initial_input", "Requested gear is an integer in [-1,7]; zero is neutral.");
                    IntegerInputs[i] = true; InputMinimum[i] = -1; InputMaximum[i] = 7;
                    goto case ComponentKind.NeedleDriver;
                case ComponentKind.Solenoid:
                    p0 = Convert(c.Resistance, Unit.Ohm, c.Id, "resistance"); p1 = Convert(c.Inductance, Unit.Henry, c.Id, "inductance");
                    p2 = Convert(c.Solenoid!.InductanceGradient, Unit.HenryPerMeter, c.Id, "solenoid.inductance_gradient");
                    p3 = Convert(c.InitialCurrent, Unit.Ampere, c.Id, "initial_current");
                    double reference = Convert(c.Solenoid.ReferencePosition, Unit.Meter, c.Id, "solenoid.reference_position");
                    int coilSlot = Array.IndexOf(solenoidComponents, i);
                    try
                    {
                        var law = new LinearGapSolenoid(p0, p1, reference, p2); double l = law.Inductance(Nodes[a].Position);
                        Require(l > 0 && Numeric.Finite(l) && Numeric.Finite(l * p3) && Numeric.Finite(.5 * p2 * p3 * p3),
                            DiagnosticCode.Range, c.Id, "solenoid.initial", "Initial position/current must have positive finite inductance and representable magnetic state.");
                        Solenoids[coilSlot] = new(i, Nodes[a].Index, l * p3, law);
                    }
                    catch (ArgumentException error) { throw new ModelCompileException(DiagnosticCode.Range, c.Id, "solenoid", error.Message); }
                    Require(c.Coupling == default && c.Stiffness == default && c.Damping == default && c.RestAngle == default && c.Ratio == 1 && c.Area == default &&
                        c.Conductance == default && c.AmbientTemperature == default && c.ReservoirPressure == default,
                        DiagnosticCode.Schema, c.Id, "parameters", "A solenoid accepts its R/L/gradient/reference/current, voltage and thermal sink.");
                    SolenoidByComponent[i] = coilSlot;
                    break;
                case ComponentKind.TravelStop:
                    Require(!stopComponents.TakeWhile(index => index != i).Any(index => cs[index].NodeA == c.NodeA) &&
                        !PistonComponents.Any(index => cs[index].NodeA == c.NodeA), DiagnosticCode.Connection, c.Id, "node_a", "A slider has one travel-stop owner; hydraulic pistons already own stops.");
                    int stopSlot = Array.IndexOf(stopComponents, i);
                    try { TravelStops[stopSlot] = new(i, Nodes[a].Index, new(
                        Convert(c.TravelStop!.MinimumPosition, Unit.Meter, c.Id, "travel_stop.minimum_position"),
                        Convert(c.TravelStop.MaximumPosition, Unit.Meter, c.Id, "travel_stop.maximum_position"),
                        Convert(c.TravelStop.Stiffness, Unit.NewtonPerMeter, c.Id, "travel_stop.stiffness"))); }
                    catch (ModelCompileException) { throw; }
                    catch (ArgumentException error) { throw new ModelCompileException(DiagnosticCode.Range, c.Id, "travel_stop", error.Message); }
                    StopByComponent[i] = stopSlot;
                    goto case ComponentKind.NeedleDriver;
                case ComponentKind.NeedleDriver:
                    Require(c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default && c.Stiffness == default &&
                        c.Damping == default && c.RestAngle == default && c.Ratio == 1 && c.Area == default && c.Conductance == default && c.AmbientTemperature == default && c.ReservoirPressure == default,
                        DiagnosticCode.Schema, c.Id, "parameters", "Stop/driver components accept only their typed definition and declared node.");
                    break;
                case ComponentKind.HydraulicPiston:
                    var pistonDefinition = c.HydraulicPiston!;
                    p0 = Convert(pistonDefinition.FrontArea, Unit.SquareMeter, c.Id, "hydraulic_piston.front_area");
                    p1 = Convert(pistonDefinition.BackArea, Unit.SquareMeter, c.Id, "hydraulic_piston.back_area");
                    p2 = Convert(pistonDefinition.BackPressure, carrier < 0 ? Unit.Pascal : Unit.None, c.Id, "hydraulic_piston.back_pressure");
                    Require(p2 >= 0, DiagnosticCode.Range, c.Id, "hydraulic_piston.back_pressure", "Back reservoir gauge pressure must be nonnegative.");
                    try { Pistons[i] = new(p0, p1,
                        Convert(pistonDefinition.MinimumPosition, Unit.Meter, c.Id, "hydraulic_piston.minimum_position"),
                        Convert(pistonDefinition.MaximumPosition, Unit.Meter, c.Id, "hydraulic_piston.maximum_position"),
                        Convert(pistonDefinition.StopStiffness, Unit.NewtonPerMeter, c.Id, "hydraulic_piston.stop_stiffness"),
                        Convert(pistonDefinition.ContactPosition, Unit.Meter, c.Id, "hydraulic_piston.contact_position"),
                        Convert(pistonDefinition.ContactStiffness, Unit.NewtonPerMeter, c.Id, "hydraulic_piston.contact_stiffness")); }
                    catch (ArgumentException error) { throw new ModelCompileException(DiagnosticCode.Range, c.Id, "hydraulic_piston", error.Message); }
                    state = Array.IndexOf(PistonComponents, i);
                    break;
                case ComponentKind.GasPiston:
                    Require(c.Ratio == 1 && c.Area == default && c.Stiffness == default && c.Damping == default && c.RestAngle == default &&
                        c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default && c.Conductance == default && c.AmbientTemperature == default && c.ReservoirPressure == default,
                        DiagnosticCode.Schema, c.Id, "parameters", "A gas piston accepts only its geometry, translational mass and gas chamber.");
                    break;
                case ComponentKind.PistonClutch:
                    var pistonClutchDefinition = c.PistonClutch!;
                    int pistonIndex = Array.FindIndex(cs, descriptor => descriptor.Id == pistonClutchDefinition.PistonComponent);
                    Require(pistonIndex >= 0 && cs[pistonIndex].Kind == ComponentKind.HydraulicPiston, DiagnosticCode.Connection, c.Id, "piston_clutch.piston_component", "Contact clutch requires an explicit hydraulic piston component.");
                    double radius = Convert(pistonClutchDefinition.EffectiveRadius, Unit.Meter, c.Id, "piston_clutch.effective_radius");
                    Require(radius > 0 && Numeric.Finite(pistonClutchDefinition.StaticFriction) && Numeric.Finite(pistonClutchDefinition.SlidingFriction) && pistonClutchDefinition.StaticFriction >= pistonClutchDefinition.SlidingFriction && pistonClutchDefinition.SlidingFriction >= 0 && pistonClutchDefinition.FrictionSurfaces is >= 1 and <= 128,
                        DiagnosticCode.Range, c.Id, "piston_clutch", "Use positive radius, nonnegative static/sliding friction and 1..128 surfaces.");
                    PistonFriction[i] = new(pistonIndex, radius, pistonClutchDefinition.StaticFriction, pistonClutchDefinition.SlidingFriction, pistonClutchDefinition.FrictionSurfaces);
                    p3 = c.Ratio; Require(Numeric.Finite(p3) && p3 != 0 && (b >= 0 || p3 == 1), DiagnosticCode.Range, c.Id, "ratio", "Use a finite nonzero ratio, or one for a ground brake.");
                    state = Array.IndexOf(ClutchComponents, i);
                    break;
                case ComponentKind.PressureDutyController:
                case ComponentKind.PressureController:
                    var control = c.PressureController; var dutyControl = c.PressureDutyController;
                    ulong period = dutyController ? dutyControl!.SamplePeriodNanoseconds : control!.SamplePeriodNanoseconds;
                    p0 = Convert(dutyController ? dutyControl!.ProportionalGain : control!.ProportionalGain, dutyController ? Unit.FractionPerPascal : Unit.VoltPerPascal, c.Id, "pressure_controller.proportional_gain");
                    p1 = Convert(dutyController ? dutyControl!.IntegralGain : control!.IntegralGain, dutyController ? Unit.FractionPerPascalSecond : Unit.VoltPerPascalSecond, c.Id, "pressure_controller.integral_gain");
                    p2 = Convert(dutyController ? dutyControl!.MinimumDuty : control!.MinimumVoltage, dutyController ? Unit.Fraction : Unit.Volt, c.Id, "pressure_controller.minimum_output");
                    p3 = Convert(dutyController ? dutyControl!.MaximumDuty : control!.MaximumVoltage, dutyController ? Unit.Fraction : Unit.Volt, c.Id, "pressure_controller.maximum_output");
                    _ = Convert(dutyController ? dutyControl!.InitialIntegralDuty : control!.InitialIntegralVoltage, dutyController ? Unit.Fraction : Unit.Volt, c.Id, "pressure_controller.initial_integral");
                    Require(initial >= 0 && p0 >= 0 && p1 >= 0 && p2 < p3 && (!dutyController || p2 >= -1 && p3 <= 1), DiagnosticCode.Range, c.Id, "pressure_controller", "Use nonnegative setpoint/gains, increasing output limits and duty bounds within [-1,1].");
                    Require(period is > 0 and <= 1_000_000_000 && period % StepNanoseconds == 0,
                        DiagnosticCode.Range, c.Id, "pressure_controller.sample_period_ns", "Sampling period must be 1 ns..1 s and a whole number of model ticks.");
                    Require(c.Ratio == 1 && c.Area == default && c.Stiffness == default && c.Damping == default && c.RestAngle == default &&
                        c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default && c.Conductance == default && c.AmbientTemperature == default && c.ReservoirPressure == default,
                        DiagnosticCode.Schema, c.Id, "parameters", "A pressure controller accepts only its sensor, setpoint and PI/actuator parameters.");
                    state = Array.IndexOf(controllerComponents, i);
                    break;
                case ComponentKind.HydraulicPump:
                    p0 = Convert(c.HydraulicPump!.Displacement, Unit.CubicMeterPerRadian, c.Id, "hydraulic_pump.displacement");
                    p2 = Convert(c.ReservoirPressure, carrier < 0 ? Unit.Pascal : Unit.None, c.Id, "reservoir_pressure");
                    Require(p0 > 0 && p2 >= 0, DiagnosticCode.Range, c.Id, "hydraulic_pump", "Use positive displacement and nonnegative reservoir gauge pressure.");
                    Require(c.Ratio == 1 && c.Area == default && c.Stiffness == default && c.Damping == default && c.RestAngle == default &&
                        c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default && c.Conductance == default && c.AmbientTemperature == default,
                        DiagnosticCode.Schema, c.Id, "parameters", "An ideal pump accepts only displacement, shaft/outlet/inlet ports and reservoir pressure.");
                    state = Array.IndexOf(PumpComponents, i);
                    break;
                case ComponentKind.HydraulicRelief:
                case ComponentKind.HydraulicResistance:
                case ComponentKind.HydraulicOrifice:
                case ComponentKind.HydraulicSpoolValve:
                    bool turbulent = c.Kind is ComponentKind.HydraulicOrifice or ComponentKind.HydraulicSpoolValve;
                    p0 = Convert(c.HydraulicRestriction!.Coefficient, turbulent ? Unit.CubicMeterPerSecondSqrtPascal : Unit.CubicMeterPerSecondPascal, c.Id, "hydraulic_restriction.coefficient");
                    p1 = Convert(c.HydraulicRestriction.TransitionPressure, turbulent ? Unit.Pascal : Unit.None, c.Id, "hydraulic_restriction.transition_pressure");
                    p2 = Convert(c.ReservoirPressure, b < 0 ? Unit.Pascal : Unit.None, c.Id, "reservoir_pressure");
                    p3 = Convert(c.HydraulicRestriction.CrackingPressure, relief ? Unit.Pascal : Unit.None, c.Id, "hydraulic_restriction.cracking_pressure");
                    Require(p3 >= 0 && p0 >= 0 && (!turbulent || p1 > 0) && p2 >= 0, DiagnosticCode.Range, c.Id, "hydraulic_restriction", "Use nonnegative conductance/flow coefficient and reservoir gauge pressure; turbulent transition pressure must be positive.");
                    Require(initial is >= 0 and <= 1, DiagnosticCode.Range, c.Id, "initial_input", "Valve opening must be in [0,1].");
                    Require(c.Ratio == 1 && c.Area == default && c.Stiffness == default && c.Damping == default && c.RestAngle == default &&
                        c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default && c.Conductance == default && c.AmbientTemperature == default,
                        DiagnosticCode.Schema, c.Id, "parameters", "Hydraulic restrictions accept only flow parameters, pressure ports, opening and a thermal sink.");
                    HydraulicLaws[i] = new(p0, p1, relief ? p3 : null); state = Array.IndexOf(HydraulicComponents, i);
                    if (spool)
                    {
                        int owner = Array.FindIndex(cs, descriptor => descriptor.Id == c.SpoolValve!.PistonComponent);
                        Require(owner >= 0 && cs[owner].Kind == ComponentKind.HydraulicPiston, DiagnosticCode.Connection, c.Id, "spool_valve.piston_component", "A metering land requires an explicit hydraulic piston component.");
                        int spoolNode = FindNode(cs[owner].NodeA);
                        Require(spoolNode >= 0 && Nodes[spoolNode].Domain == Domain.Translational, DiagnosticCode.Connection, c.Id, "spool_valve.piston_component", "The referenced piston needs a translational node.");
                        double closedPosition = Convert(c.SpoolValve!.ClosedPosition, Unit.Meter, c.Id, "spool_valve.closed_position"),
                            fullOpenPosition = Convert(c.SpoolValve.FullOpenPosition, Unit.Meter, c.Id, "spool_valve.full_open_position");
                        try { SpoolValves[i] = new(owner, Array.IndexOf(PistonComponents, owner), Nodes[spoolNode].Index,
                            new(p0, p1, closedPosition, fullOpenPosition)); }
                        catch (ArgumentException error) { throw new ModelCompileException(DiagnosticCode.Range, c.Id, "spool_valve", error.Message); }
                    }
                    break;
                case ComponentKind.HydraulicClutch:
                    int pressure = FindNode(c.HydraulicClutch!.PressureNode);
                    Require(pressure >= 0 && Nodes[pressure].Domain == Domain.Hydraulic, DiagnosticCode.Connection, c.Id, "hydraulic_clutch.pressure_node", "A pressure clutch requires a hydraulic compliance node.");
                    HydraulicActuators[i] = new(c.HydraulicClutch, Nodes[pressure].Index, c.Id);
                    p3 = c.Ratio;
                    Require(Numeric.Finite(p3) && p3 != 0 && (b >= 0 || p3 == 1), DiagnosticCode.Range, c.Id, "ratio", "Use a finite nonzero ratio, or one for a ground brake.");
                    Require(c.Area == default && c.Stiffness == default && c.Damping == default && c.RestAngle == default &&
                        c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default && c.Conductance == default && c.AmbientTemperature == default && c.ReservoirPressure == default,
                        DiagnosticCode.Schema, c.Id, "parameters", "A pressure clutch accepts only its actuator geometry, rotational ports, ratio and thermal sink.");
                    state = Array.IndexOf(ClutchComponents, i);
                    break;
                case ComponentKind.TorqueConverter:
                    Require(c.Ratio == 1 && c.Stiffness == default && c.Damping == default && c.RestAngle == default &&
                        c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default &&
                        c.Conductance == default && c.AmbientTemperature == default && c.Area == default && c.ReservoirPressure == default,
                        DiagnosticCode.Schema, c.Id, "parameters", "A torque converter accepts only its maps, pump/turbine ports and optional thermal sink.");
                    Converters[i] = new(c.Converter!, c.Id); state = Array.IndexOf(ConverterComponents, i);
                    break;
                case ComponentKind.IdealGear:
                case ComponentKind.PlanetaryGear:
                case ComponentKind.DoublePinionPlanetaryGear:
                case ComponentKind.CarrierGear:
                    Require(c.Stiffness == default && c.Damping == default && c.RestAngle == default &&
                        c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default &&
                        c.Conductance == default && c.AmbientTemperature == default && c.Area == default && c.ReservoirPressure == default,
                        DiagnosticCode.Schema, c.Id, "parameters", "Ideal gears accept only their ratio and rotational ports; omit unrelated physical parameters.");
                    p3 = c.Ratio;
                    Require(Numeric.Finite(p3) && (c.Kind is ComponentKind.IdealGear or ComponentKind.CarrierGear ? p3 != 0 : p3 > 1),
                        DiagnosticCode.Range, c.Id, "ratio", "An ideal or carrier-relative gear needs a finite nonzero signed ratio; a planetary ring/sun ratio must exceed one.");
                    state = Array.IndexOf(GearComponents, i);
                    break;
                case ComponentKind.Clutch:
                    p0 = Convert(c.Friction!.StaticCapacity, Unit.NewtonMeter, c.Id, "friction.static_capacity");
                    p1 = Convert(c.Friction.SlidingCapacity, Unit.NewtonMeter, c.Id, "friction.sliding_capacity");
                    p3 = c.Ratio;
                    Require(p0 >= p1 && p1 >= 0, DiagnosticCode.Range, c.Id, "friction", "Require static capacity >= sliding capacity >= 0.");
                    Require(Numeric.Finite(p3) && p3 != 0 && (b >= 0 || p3 == 1), DiagnosticCode.Range, c.Id, "ratio", "Use a finite nonzero ratio, or one for a ground brake.");
                    Require(initial is >= 0 and <= 1, DiagnosticCode.Range, c.Id, "initial_input", "Engagement must be a fraction in [0,1].");
                    state = Array.IndexOf(ClutchComponents, i);
                    break;
                case ComponentKind.PremixedCombustion:
                    Require(NodeMixtures[b] is not null, DiagnosticCode.Connection, c.Id, "node_b", "Combustion requires a gas node with explicit premixed composition.");
                    Require(BurnerByGas[Nodes[b].Index] < 0, DiagnosticCode.Connection, c.Id, "node_b", "A gas chamber has at most one combustion component.");
                    int cylinderIndex = GasCylinderByNode[b];
                    Require(cylinderIndex < 0 || cs[cylinderIndex].NodeA == c.NodeA, DiagnosticCode.Connection, c.Id, "node_a", "Combustion must use the moving chamber's own crank.");
                    var burn = c.Combustion!;
                    double cycle = Convert(burn.CycleAngle, Unit.Radian, c.Id, "combustion.cycle_angle"),
                        start = Convert(burn.StartAngle, Unit.Radian, c.Id, "combustion.start_angle"),
                        duration = Convert(burn.DurationAngle, Unit.Radian, c.Id, "combustion.duration_angle");
                    try { Burners[i] = new(Nodes[a].Index, Nodes[b].Index, new(cycle, start, duration, burn.ShapeExponent, burn.BurnCoefficient)); }
                    catch (ArgumentException error) { throw new ModelCompileException(DiagnosticCode.Range, c.Id, "combustion", error.Message); }
                    BurnerByGas[Nodes[b].Index] = i;
                    Require(initial is >= 0 and <= 1, DiagnosticCode.Range, c.Id, "initial_input", "Burn multiplier must be in [0,1].");
                    break;
                case ComponentKind.SealedCylinder:
                    Cylinders[i] = new(c.Cylinder!, c.Id, Nodes[a].Position);
                    break;
                case ComponentKind.Shaft:
                case ComponentKind.LinearSpring:
                    if (linearSpring) state = linearSpringSlot++;
                    p0 = Convert(c.Stiffness, linearSpring ? Unit.NewtonPerMeter : Unit.NewtonMeterPerRadian, c.Id, "stiffness");
                    p1 = Convert(c.Damping, linearSpring ? Unit.NewtonSecondPerMeter : Unit.NewtonMeterSecondPerRadian, c.Id, "damping");
                    p2 = Convert(c.RestAngle, linearSpring ? Unit.Meter : Unit.Radian, c.Id, "rest_angle");
                    p3 = c.Ratio;
                    Require(p0 >= 0 && p1 >= 0 && Numeric.Finite(p3) && p3 != 0 && (b >= 0 || p3 == 1),
                        DiagnosticCode.Range, c.Id, "shaft", "Invalid stiffness, damping, or ratio.");
                    break;
                case ComponentKind.DcMotor:
                case ComponentKind.BatteryMotor:
                    p0 = Convert(c.Resistance, Unit.Ohm, c.Id, "resistance");
                    p1 = Convert(c.Inductance, Unit.Henry, c.Id, "inductance");
                    p2 = Convert(c.Coupling, Unit.NewtonMeterPerAmpere, c.Id, "coupling");
                    p3 = Convert(c.InitialCurrent, Unit.Ampere, c.Id, "initial_current");
                    Require(p0 >= 0 && p1 > 0, DiagnosticCode.Range, c.Id, "motor", "R must be nonnegative and L positive.");
                    if (batteryMotor) Require(initial is >= -1 and <= 1, DiagnosticCode.Range, c.Id, "initial_input", "Motor duty must lie within [-1,1].");
                    state = dynamics++;
                    break;
                case ComponentKind.ResistiveLoad:
                    p0 = Convert(c.Resistance, Unit.Ohm, c.Id, "resistance");
                    Require(p0 > 0 && initial is >= 0 and <= 1, DiagnosticCode.Range, c.Id, "resistive_load", "Use positive resistance and opening in [0,1].");
                    Require(c.Area == default && c.Stiffness == default && c.Damping == default && c.RestAngle == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default && c.Conductance == default && c.AmbientTemperature == default && c.ReservoirPressure == default && c.Ratio == 1,
                        DiagnosticCode.Schema, c.Id, "parameters", "A resistive load accepts only resistance, battery port, opening and heat sink.");
                    break;
                case ComponentKind.ThermalLink:
                    p0 = Convert(c.Conductance, Unit.WattPerKelvin, c.Id, "conductance");
                    p1 = Convert(c.AmbientTemperature, b < 0 ? Unit.Kelvin : Unit.None, c.Id, "ambient_temperature");
                    Require(p0 >= 0 && (b >= 0 || p1 > 0), DiagnosticCode.Range, c.Id, "thermal", "Invalid conductance or absolute temperature.");
                    break;
                case ComponentKind.LiquidFuelInjector:
                    p0 = Convert(c.Area, Unit.SquareMeter, c.Id, "area"); p1 = c.DischargeCoefficient;
                    Require(NodeMixtures[a] is not null, DiagnosticCode.Connection, c.Id, "node_a", "Liquid injection requires a tracked gas receiver.");
                    Require(c.NodeB == 0 && c.HeatNode == 0 && c.Ratio == 1 && c.Stiffness == default && c.Damping == default &&
                        c.RestAngle == default && c.Resistance == default && c.Inductance == default && c.Coupling == default &&
                        c.InitialCurrent == default && c.Conductance == default && c.ReservoirPressure == default && c.AmbientTemperature == default,
                        DiagnosticCode.Schema, c.Id, "parameters", "A liquid injector accepts nozzle geometry, finite rail and cycle timing; nozzle heat enters its film wall.");
                    break;
                case ComponentKind.GasFuelInjector:
                    var injectorDefinition = c.FuelInjector!; int injectorCrank = FindNode(injectorDefinition.CrankNode);
                    Require(injectorCrank >= 0 && Nodes[injectorCrank].Domain == Domain.Rotational && b >= 0 && NodeMixtures[a] is not null && NodeMixtures[b] is not null, DiagnosticCode.Connection, c.Id, "fuel_injector", "A fuel injector needs finite tracked source/receiver gas chambers and a rotational timing crank.");
                    Require(SameGas(NodeGases[a]!, NodeGases[b]!) && NodeMixtures[a]!.Compatible(NodeMixtures[b]), DiagnosticCode.Connection, c.Id, "node_b", "Metered gas ports must share R, gamma, heating value and stoichiometric ratio.");
                    int geometryOwner = GasCylinderByNode[b];
                    Require(geometryOwner < 0 || GasPistons[geometryOwner] is not null || cs[geometryOwner].NodeA == injectorDefinition.CrankNode, DiagnosticCode.Connection, c.Id, "fuel_injector.crank_node", "A moving crank chamber uses its own timing crank.");
                    p0 = Convert(c.Area, Unit.SquareMeter, c.Id, "area"); p1 = c.DischargeCoefficient;
                    Require(p0 > 0 && Numeric.Finite(p1) && p1 > 0 && p1 <= 1, DiagnosticCode.Range, c.Id, "fuel_injector.area", "Use positive nozzle area and discharge coefficient in (0,1].");
                    double injectionCycle = Convert(injectorDefinition.CycleAngle, Unit.Radian, c.Id, "fuel_injector.cycle_angle"), injectionStart = Convert(injectorDefinition.StartAngle, Unit.Radian, c.Id, "fuel_injector.start_angle"), injectionDuration = Convert(injectorDefinition.DurationAngle, Unit.Radian, c.Id, "fuel_injector.duration_angle"), maxDose = Convert(injectorDefinition.MaximumDose, Unit.Kilogram, c.Id, "fuel_injector.maximum_dose");
                    int injectorSlot = Array.IndexOf(injectorComponents, i);
                    try { FuelInjectors[injectorSlot] = new(i, Nodes[injectorCrank].Index, new(injectionCycle, injectionStart, injectionDuration, maxDose)); }
                    catch (ArgumentException error) { throw new ModelCompileException(DiagnosticCode.Range, c.Id, "fuel_injector", error.Message); }
                    Require(initial >= 0 && initial <= maxDose, DiagnosticCode.Range, c.Id, "initial_input", "Fuel dose must be in [0,maximum_dose] kg.");
                    Require(c.ReservoirPressure == default && c.AmbientTemperature == default && c.Ratio == 1 && c.Stiffness == default && c.Damping == default && c.RestAngle == default && c.Resistance == default && c.Inductance == default && c.Coupling == default && c.InitialCurrent == default && c.Conductance == default && c.ValveTiming is null, DiagnosticCode.Schema, c.Id, "parameters", "A finite gas fuel injector accepts only nozzle geometry, timing and dose.");
                    InjectorByComponent[i] = injectorSlot;
                    break;
                case ComponentKind.GasOrifice:
                    p0 = Convert(c.Area, Unit.SquareMeter, c.Id, "area");
                    p1 = c.DischargeCoefficient;
                    p2 = Convert(c.ReservoirPressure, b < 0 ? Unit.Pascal : Unit.None, c.Id, "reservoir_pressure");
                    p3 = Convert(c.AmbientTemperature, b < 0 ? Unit.Kelvin : Unit.None, c.Id, "reservoir_temperature");
                    Require(initial is >= 0 and <= 1, DiagnosticCode.Range, c.Id, "initial_input", "Opening must be a fraction in [0, 1].");
                    Require(b >= 0 || (p2 > 0 && p3 > 0), DiagnosticCode.Range, c.Id, "reservoir",
                        "A reservoir orifice needs a positive absolute pressure and temperature.");
                    try { _ = new Orifice(p0, p1); }
                    catch (ArgumentException error) { throw new ModelCompileException(DiagnosticCode.Range, c.Id, "orifice", error.Message); }
                    Require(b < 0 || SameGas(NodeGases[a]!, NodeGases[b]!), DiagnosticCode.Connection, c.Id, "node_b",
                        "Connected gas volumes must share one gas constant and gamma.");
                    Require(b < 0 || (NodeMixtures[a] is null ? NodeMixtures[b] is null : NodeMixtures[a]!.Compatible(NodeMixtures[b])),
                        DiagnosticCode.Connection, c.Id, "node_b", "Connected gases must share premixed tracking, heating value and stoichiometric ratio.");
                    break;
                case ComponentKind.FiniteFuelFilm:
                case ComponentKind.FuelFilm:
                    Require(NodeMixtures[a] is not null,DiagnosticCode.Connection,c.Id,"node_a","A film requires a tracked gas receiver with explicit heating value.");
                    var filmDefinition=c.FuelFilm!;double filmMass=Convert(filmDefinition.InitialMass,Unit.Kilogram,c.Id,"fuel_film.initial_mass"),filmTemperature=Convert(filmDefinition.InitialTemperature,Unit.Kelvin,c.Id,"fuel_film.initial_temperature"),filmSpecificHeat=Convert(filmDefinition.LiquidSpecificHeat,Unit.JoulePerKilogramKelvin,c.Id,"fuel_film.liquid_specific_heat"),filmSaturation=Convert(filmDefinition.SaturationTemperature,Unit.Kelvin,c.Id,"fuel_film.saturation_temperature"),filmLatent=Convert(filmDefinition.LatentInternalEnergy,Unit.JoulePerKilogram,c.Id,"fuel_film.latent_internal_energy");
                    p0=Convert(c.Conductance,Unit.WattPerKelvin,c.Id,"conductance");int filmSlot=Array.IndexOf(filmComponents,i);
                    Require((c.Kind == ComponentKind.FiniteFuelFilm) == (filmDefinition.FiniteVolumeDensity != default), DiagnosticCode.Schema, c.Id,
                        "fuel_film.finite_volume_density", "Declare finite displacement density only for an explicit finite fuel film.");
                    FuelPhaseEquilibrium? phase = null;
                    double referencePressure = 0, minimumTemperature = 0, maximumTemperature = 0;
                    if (filmDefinition.PhaseEquilibrium is { } equilibrium)
                    {
                        referencePressure = Convert(equilibrium.ReferencePressure, Unit.Pascal, c.Id, "fuel_film.phase_equilibrium.reference_pressure");
                        minimumTemperature = Convert(equilibrium.MinimumTemperature, Unit.Kelvin, c.Id, "fuel_film.phase_equilibrium.minimum_temperature");
                        maximumTemperature = Convert(equilibrium.MaximumTemperature, Unit.Kelvin, c.Id, "fuel_film.phase_equilibrium.maximum_temperature");
                        Require(cs.Count(x => x.Kind is ComponentKind.FuelFilm or ComponentKind.FiniteFuelFilm && x.NodeA == c.NodeA) == 1,
                            DiagnosticCode.Connection, c.Id, "fuel_film.phase_equilibrium", "An equilibrium receiver has one liquid film and one set of phase properties.");
                    }
                    try
                    {
                        var law = new EquilibriumFuelFilm(filmSpecificHeat, NodeGases[a]!.IsochoricHeatCapacityJoulePerKilogramKelvin, filmSaturation, filmLatent, p0);
                        if (filmDefinition.PhaseEquilibrium is not null)
                            phase = new(law, NodeGases[a]!.GasConstantJoulePerKilogramKelvin, referencePressure, minimumTemperature, maximumTemperature);
                        FiniteTankFuelEquilibrium? finite = null;
                        if (filmDefinition.FiniteVolumeDensity != default)
                        {
                            double density = Convert(filmDefinition.FiniteVolumeDensity, Unit.KilogramPerCubicMeter, c.Id, "fuel_film.finite_volume_density");
                            Require(phase is not null && density > 0, DiagnosticCode.Range, c.Id, "fuel_film.finite_volume_density", "Finite liquid displacement requires explicit phase equilibrium and positive density.");
                            Require(TankHeadspaceByNode[a] < 0 && (GasCylinderByNode[a] < 0 || GasPistons[GasCylinderByNode[a]] is null), DiagnosticCode.Connection, c.Id, "fuel_film.finite_volume_density", "Use a fixed cavity or gas-cylinder receiver without another liquid-volume owner.");
                            finite = new(phase!, Nodes[a].Storage, density);
                            Require(filmMass / density < Nodes[a].Storage, DiagnosticCode.Range, c.Id, "fuel_film.initial_mass", "Liquid displacement must leave positive initial gas volume.");
                            FiniteFilmByGas[Nodes[a].Index] = filmSlot; HasFiniteFuelReceivers = true;
                        }
                        FuelFilms[filmSlot] = new(i, Nodes[a].Index, Nodes[b].Index, Nodes[b].Storage, NodeMixtures[a]!.Lhv, filmMass,
                            phase is null ? law.CreateState(filmMass, filmTemperature) : phase.CreateLiquidState(filmMass, filmTemperature), law, phase, finite);
                    }
                    catch(ModelCompileException){throw;}
                    catch(ArgumentException error){throw new ModelCompileException(DiagnosticCode.Range,c.Id,"fuel_film",error.Message);}
                    Require(c.Ratio==1&&c.Area==default&&c.Stiffness==default&&c.Damping==default&&c.RestAngle==default&&c.Resistance==default&&c.Inductance==default&&c.Coupling==default&&c.InitialCurrent==default&&c.ReservoirPressure==default&&c.AmbientTemperature==default,DiagnosticCode.Schema,c.Id,"parameters","A film accepts only phase properties, finite wall and receiver and conductance.");
                    FilmByComponent[i]=filmSlot;
                    break;
                case ComponentKind.GasHeatLink:
                    p0 = Convert(c.Conductance, Unit.WattPerKelvin, c.Id, "conductance");
                    Require(p0 >= 0, DiagnosticCode.Range, c.Id, "conductance", "Conductance must be nonnegative.");
                    break;
            }
            if (orifice && !injector || combustion || clutch || liquid) { InputMinimum[i] = 0; InputMaximum[i] = 1; }
            if (injector) { InputMinimum[i] = 0; InputMaximum[i] = FuelInjectors[InjectorByComponent[i]].Profile.MaximumDoseKilograms; }
            if (load) { InputMinimum[i] = 0; InputMaximum[i] = 1; }
            if (batteryMotor) { InputMinimum[i] = -1; InputMaximum[i] = 1; }
            if (controller) InputMinimum[i] = 0;
            if (channelled) InputIndices.Add(c.InputChannel, i);
            Components[i] = new(c.Id, c.Kind, a, b, heat, state, c.InputChannel, initial, p0, p1, p2, p3, carrier);
        }
        for (int k = 0; k < liquidInjectorComponents.Length; ++k)
        {
            int index = liquidInjectorComponents[k]; var railDefinition = cs[index].LiquidFuelInjector!;
            var component = Components[index]; uint id = component.Id;
            int target = Array.FindIndex(Components, c => c.Id == railDefinition.FilmComponent);
            Require(target >= 0 && FilmByComponent[target] >= 0 && Components[target].A == component.A,
                DiagnosticCode.Connection, id, "liquid_fuel_injector.film_component", "Target must be a fuel film at this gas receiver.");
            int crank = FindNode(railDefinition.CrankNode), owner = GasCylinderByNode[component.A];
            Require(crank >= 0 && Nodes[crank].Domain == Domain.Rotational,
                DiagnosticCode.Connection, id, "liquid_fuel_injector.crank_node", "Use a rotational timing crank.");
            Require(owner < 0 || GasPistons[owner] is not null || cs[owner].NodeA == railDefinition.CrankNode,
                DiagnosticCode.Connection, id, "liquid_fuel_injector.crank_node", "A moving crank chamber uses its own timing crank.");
            var targetFilm = FuelFilms[FilmByComponent[target]];
            double temperature = Convert(railDefinition.SupplyTemperature, Unit.Kelvin, id, "liquid_fuel_injector.supply_temperature");
            double maximum = Convert(railDefinition.MaximumDose, Unit.Kilogram, id, "liquid_fuel_injector.maximum_dose");
            Require(targetFilm.LiquidTemperatureValid(temperature),
                DiagnosticCode.Range, id, "liquid_fuel_injector.supply_temperature", "Supply liquid must be inside the film's declared liquid temperature range.");
            Require(component.InitialInput >= 0 && component.InitialInput <= maximum,
                DiagnosticCode.Range, id, "initial_input", "Requested dose must be in [0,maximum_dose] kg.");
            double mass = Convert(railDefinition.InitialMass, Unit.Kilogram, id, "liquid_fuel_injector.initial_mass");
            double pressure = Convert(railDefinition.InitialPressure, Unit.Pascal, id, "liquid_fuel_injector.initial_pressure");
            Require(targetFilm.Phase is null || mass == 0 || targetFilm.Phase.TrySaturationPressure(temperature, out double saturation) && FuelPhaseEquilibrium.PressureAllowsLiquid(pressure, saturation),
                DiagnosticCode.Range, id, "liquid_fuel_injector.initial_pressure", "Liquid rail pressure must be at least its saturation pressure; raise pressure or lower supply temperature.");
            double density = Convert(railDefinition.LiquidDensity, Unit.KilogramPerCubicMeter, id, "liquid_fuel_injector.liquid_density");
            Require(targetFilm.FiniteVolume is null || density == targetFilm.FiniteVolume.DensityKilogramsPerCubicMeter, DiagnosticCode.Connection, id,
                "liquid_fuel_injector.liquid_density", "Finite receiver and liquid supply must declare the same density.");
            double compliance = Convert(railDefinition.PressureCompliance, Unit.CubicMeterPerPascal, id, "liquid_fuel_injector.pressure_compliance");
            try
            {
                var profile = new FuelDoseProfile(Convert(railDefinition.CycleAngle, Unit.Radian, id, "liquid_fuel_injector.cycle_angle"),
                    Convert(railDefinition.StartAngle, Unit.Radian, id, "liquid_fuel_injector.start_angle"),
                    Convert(railDefinition.DurationAngle, Unit.Radian, id, "liquid_fuel_injector.duration_angle"), maximum);
                var rail = new CompliantLiquidRail(mass, pressure, density, compliance, component.P0, component.P1);
                double specificEnergy = targetFilm.LiquidState(1, temperature).ThermalEnergyJoules;
                LiquidFuelInjectors[k] = new(index, FilmByComponent[target], new(index, Nodes[crank].Index, profile),
                    rail, temperature, specificEnergy, targetFilm.HeatingValue);
                if (railDefinition.Needle is { } needle)
                {
                    int needleNode = FindNode(needle.NeedleNode);
                    Require(needleNode >= 0 && Nodes[needleNode].Domain == Domain.Translational, DiagnosticCode.Connection, id,
                        "liquid_fuel_injector.needle_node", "Needle opening requires a translational node.");
                    double closed = Convert(needle.ClosedPosition, Unit.Meter, id, "liquid_fuel_injector.closed_position");
                    double open = Convert(needle.FullOpenPosition, Unit.Meter, id, "liquid_fuel_injector.full_open_position");
                    Require(Numeric.Finite(open - closed) && open > closed, DiagnosticCode.Range, id, "liquid_fuel_injector.needle", "Full-open position must exceed closed position.");
                    LiquidFuelInjectors[k] = LiquidFuelInjectors[k] with { Needle = new(Nodes[needleNode].Index, closed, open) };
                }
            }
            catch (ModelCompileException) { throw; }
            catch (ArgumentException error) { throw new ModelCompileException(DiagnosticCode.Range, id, "liquid_fuel_injector", error.Message); }
            LiquidInjectorByComponent[index] = k; InputMinimum[index] = 0; InputMaximum[index] = maximum;
        }
        for (int k = 0; k < controllerComponents.Length; ++k)
        {
            int index = controllerComponents[k]; var c = Components[index]; bool duty = c.Kind == ComponentKind.PressureDutyController;
            var control = cs[index].PressureController; var dutyControl = cs[index].PressureDutyController;
            ulong target = duty ? dutyControl!.TargetChannel : control!.TargetChannel, period = duty ? dutyControl!.SamplePeriodNanoseconds : control!.SamplePeriodNanoseconds;
            Require(InputIndices.TryGetValue(target, out int motor) && Components[motor].Kind == (duty ? ComponentKind.BatteryMotor : ComponentKind.DcMotor),
                DiagnosticCode.Connection, c.Id, "pressure_controller.target_channel", "Target must match the controller output: DC motor voltage or battery motor duty.");
            Require(ControlledInputs.Add(target), DiagnosticCode.Channel, c.Id, "pressure_controller.target_channel", "Each motor input can have only one controller owner.");
            Require(Components[motor].InitialInput >= c.P2 && Components[motor].InitialInput <= c.P3,
                DiagnosticCode.Range, c.Id, "pressure_controller.target_channel", "The motor's initial voltage must lie within the controller limits.");
            PressureControllers[k] = new(index, Nodes[c.A].Index, motor, target, period,
                Convert(duty ? dutyControl!.InitialIntegralDuty : control!.InitialIntegralVoltage, duty ? Unit.Fraction : Unit.Volt, c.Id, "pressure_controller.initial_integral"), new(c.P0, c.P1, c.P2, c.P3), duty);
        }
        foreach (ulong channel in ControlledInputs) InputIndices.Remove(channel);
        for (int k = 0; k < needleDriverComponents.Length; ++k)
        {
            int index = needleDriverComponents[k]; var driver = cs[index].NeedleDriver!; var c = Components[index];
            int injector = Array.FindIndex(LiquidFuelInjectors, item => Components[item.Component].Id == driver.InjectorComponent);
            int coil = Array.FindIndex(Solenoids, item => Components[item.Component].Id == driver.SolenoidComponent);
            Require(injector >= 0 && coil >= 0 && LiquidFuelInjectors[injector].Needle is { } &&
                LiquidFuelInjectors[injector].Needle!.Position == Solenoids[coil].Position && Nodes[c.A].Index == LiquidFuelInjectors[injector].Meter.Crank,
                DiagnosticCode.Connection, c.Id, "needle_driver", "Driver requires an actuated injector, its needle solenoid and the same crank.");
            ulong period = driver.SamplePeriodNanoseconds;
            Require(period > 0 && period <= 1_000_000_000 && period % StepNanoseconds == 0,
                DiagnosticCode.Range, c.Id, "needle_driver.sample_period_ns", "Sample period must be a positive whole number of physical ticks, at most one second.");
            double voltage = Convert(driver.DriveVoltage, Unit.Volt, c.Id, "needle_driver.drive_voltage");
            Require(voltage > 0 && Components[Solenoids[coil].Component].InitialInput == 0, DiagnosticCode.Range, c.Id,
                "needle_driver.drive_voltage", "Use positive finite drive voltage and zero initial owned voltage.");
            ulong channel = Components[Solenoids[coil].Component].InputChannel;
            Require(ControlledInputs.Add(channel), DiagnosticCode.Channel, c.Id, "needle_driver.solenoid_component", "A solenoid voltage has one controller owner.");
            ulong horizon = driver.ClosurePredictionNanoseconds;
            Require(horizon == 0 || horizon >= 2 * period && horizon % StepNanoseconds == 0 && horizon / StepNanoseconds <= 4096,
                DiagnosticCode.Range, c.Id, "needle_driver.closure_prediction_ns", "Prediction horizon must be aligned, at least two sample periods and at most 4096 physical ticks; zero disables prediction.");
            InputIndices.Remove(channel); NeedleDrivers[k] = new(index, injector, coil, period, voltage, (uint)(horizon / StepNanoseconds)); NeedleDriverByComponent[index] = k;
        }
        for (int k = 0; k < dctControllers.Length; ++k)
        {
            int index = dctControllers[k]; var c = Components[index]; var d = cs[index].DualClutchController!;
            int vehicle = FindNode(d.VehicleNode), odd = Array.FindIndex(Components, item => item.Id == d.OddClutch), even = Array.FindIndex(Components, item => item.Id == d.EvenClutch);
            Require(vehicle >= 0 && Nodes[vehicle].Domain == Domain.Rotational && odd >= 0 && even >= 0 && odd != even &&
                Components[odd].Kind == ComponentKind.Clutch && Components[even].Kind == ComponentKind.Clutch && Components[odd].A == c.A && Components[even].A == c.A,
                DiagnosticCode.Connection, c.Id, "dct_controller.drive_clutches", "Use distinct ordinary odd/even drive clutches at this engine and a rotational vehicle node.");
            Require(d.Selectors is not null && d.Selectors.Count == 8, DiagnosticCode.Schema, c.Id, "dct_controller.selectors", "Supply forward 1-7 and reverse selector IDs.");
            var selectors = new int[8]; var seen = new HashSet<int> { odd, even };
            for (int i = 0; i < 8; ++i)
            {
                int selector = Array.FindIndex(Components, item => item.Id == d.Selectors![i]);
                Require(selector >= 0 && seen.Add(selector) && Components[selector].Kind == ComponentKind.Clutch && Components[selector].B >= 0 && Components[selector].P3 == 1,
                    DiagnosticCode.Connection, c.Id, "dct_controller.selectors", "Each selector must be a distinct ordinary rotational clutch with ratio one.");
                var s = Components[selector]; uint shaft = Nodes[Components[i < 7 && i % 2 == 0 ? odd : even].B].Id;
                uint hub = Nodes[s.A].Id, output = Nodes[s.B].Id;
                bool forward = cs.Any(g => g.Kind == ComponentKind.IdealGear && g.NodeA == shaft && g.NodeB == hub && g.Ratio < 0);
                bool reverse = cs.Any(g => g.Kind == ComponentKind.IdealGear && g.NodeA == shaft && g.Ratio < 0 && cs.Any(h => h.Kind == ComponentKind.IdealGear && h.NodeA == g.NodeB && h.NodeB == hub && h.Ratio < 0));
                Require((i < 7 ? forward : reverse) && cs.Any(g => g.Kind == ComponentKind.IdealGear && g.NodeA == output && g.NodeB == d.VehicleNode && g.Ratio < 0),
                    DiagnosticCode.Connection, c.Id, "dct_controller.selectors", "Selector hubs must follow the declared odd/even forward or idler reverse path and a final-drive output.");
                selectors[i] = selector;
            }
            foreach (int actuator in selectors.Concat(new[] { odd, even }))
            {
                var a = Components[actuator]; Require(a.InputChannel != 0 && a.InitialInput == 0 && ControlledInputs.Add(a.InputChannel),
                    DiagnosticCode.Channel, c.Id, "dct_controller.ownership", "Owned drive/selector channels must be distinct, initially released and have one controller owner.");
                InputIndices.Remove(a.InputChannel);
            }
            Require(d.SamplePeriodNanoseconds > 0 && d.SamplePeriodNanoseconds <= 1_000_000_000 && d.SamplePeriodNanoseconds % StepNanoseconds == 0 &&
                d.ReleaseNanoseconds >= d.SamplePeriodNanoseconds && d.EngageNanoseconds >= d.SamplePeriodNanoseconds && d.SynchronizeTimeoutNanoseconds >= d.SamplePeriodNanoseconds &&
                d.ReleaseNanoseconds <= 10_000_000_000 && d.EngageNanoseconds <= 10_000_000_000 && d.SynchronizeTimeoutNanoseconds <= 10_000_000_000 &&
                d.ReleaseNanoseconds % d.SamplePeriodNanoseconds == 0 && d.EngageNanoseconds % d.SamplePeriodNanoseconds == 0 && d.SynchronizeTimeoutNanoseconds % d.SamplePeriodNanoseconds == 0,
                DiagnosticCode.Range, c.Id, "dct_controller.timing", "Periods align to physical ticks; release, engagement and timeout are positive sample multiples.");
            double tolerance = Convert(d.SynchronizeTolerance, Unit.RadianPerSecond, c.Id, "dct_controller.synchronize_tolerance");
            double direction = Convert(d.DirectionChangeSpeedLimit, Unit.RadianPerSecond, c.Id, "dct_controller.direction_speed_limit");
            Require(tolerance > 0 && direction >= 0, DiagnosticCode.Range, c.Id, "dct_controller.speed_limits", "Use positive synchronization tolerance and nonnegative direction-change speed limit.");
            DctControllers[k] = new(index, Nodes[vehicle].Index, odd, even, selectors, d.SamplePeriodNanoseconds, d.ReleaseNanoseconds,
                d.EngageNanoseconds, d.SynchronizeTimeoutNanoseconds, tolerance, direction); DctControllerByComponent[index] = k;
        }
        CompileAtControllers(cs);
        CompileLiquidTanks(cs);
        CompileFuelLinks();
        CompileFuelChambers(cs);
        CompileFuelDischarges(cs);
        CompileFuelPipes(cs);
        CompileFuelDucts(cs);
        CompileCompressibleChambers(cs);
        CompileCompressibleNozzles(cs);
        CompileLiquidFeeds(cs);
        CompileLiquidReturns(cs);
        CompileTankHeadspaceRoutes(cs);
        EquilibriumFilmCount = FuelFilms.Count(film => film.Phase is not null);
        ValidateLiquidPhaseSources();
        Require(dynamics + thermal + 2 * gas + 3 * NodeMixtures.Count(m => m is not null) + Burners.Count(b => b is not null) + ClutchComponents.Length + GearComponents.Length + 4 * ConverterComponents.Length + hydraulic + 3 * HydraulicComponents.Length + 4 * PumpComponents.Length + 4 * PressureControllers.Length + 6 * FuelInjectors.Length + 5 * FuelFilms.Length + EquilibriumFilmCount + 9 * LiquidFuelInjectors.Length + 4 * Solenoids.Length + 3 * NeedleDrivers.Length + (HasClosurePrediction ? 5 * NeedleDrivers.Length : 0) + 9 * DctControllers.Length + 16 * AtControllers.Length + 8 * LiquidFeeds.Length + 4 * LiquidTanks.Length + 8 * LiquidReturns.Length + 2 * TankHeadspaces.Length + 3 * EquilibriumTankCount + 2 * FuelVolumes.Length + 5 * FuelLinks.Length + 3 * FuelChambers.Length + 11 * FuelDischarges.Length + 13 * FuelPipes.Length + 3 * CompressibleFuels.Length + 11 * FuelDucts.Length + 4 * CompressibleChambers.Length + 13 * CompressibleNozzles.Length + EquilibriumNozzleCount + 5 * RelaxingFuelCount + 2 * RelaxingDuctCount + RelaxingNozzleCount + ResidenceCellCount <= MaxStates, DiagnosticCode.Capacity, 0, "states", "State capacity exceeded.");
        HasValveTiming = Valves.Any(v => v is not null);
        DynamicCount = dynamics; ThermalCount = thermal;
        CoordinateStates = new bool[dynamics];
        foreach (var node in Nodes) if (node.Domain is Domain.Rotational or Domain.Translational) CoordinateStates[node.Index] = true;
        double[,] matrix = new double[dynamics, dynamics], heatMatrix = new double[thermal, thermal];
        if (HasClutches) HeatConductance = new double[thermal, thermal];
        ConstantForce = new double[dynamics]; AmbientForce = new double[thermal];
        for (int i = 0; i < SpoolValves.Length; ++i)
            if (SpoolValves[i] is { } metering)
            {
                var piston = Pistons[metering.Piston]!;
                Require(Math.Min(metering.Law.ClosedPositionMeters, metering.Law.FullOpenPositionMeters) >= piston.MinimumPositionMeters &&
                    Math.Max(metering.Law.ClosedPositionMeters, metering.Law.FullOpenPositionMeters) <= piston.MaximumPositionMeters,
                    DiagnosticCode.Range, Components[i].Id, "spool_valve", "Closed/full-open positions must lie within the referenced piston's nominal stroke.");
            }
        foreach (int i in GasPistonComponents)
        {
            int piston = Array.FindIndex(Components, c => c.Kind == ComponentKind.HydraulicPiston && c.A == Components[i].A);
            if (piston >= 0) Require(Math.Min(GasPistons[i]!.VolumeAt(Pistons[piston]!.MinimumPositionMeters), GasPistons[i]!.VolumeAt(Pistons[piston]!.MaximumPositionMeters)) > 0, DiagnosticCode.Range, Components[i].Id, "gas_piston.reference_volume", "Gas volume must remain positive throughout the shared hydraulic piston's nominal stroke.");
        }
        var channels = new List<ChannelInfo>();
        var outputs = new List<OutputBinding>();
        void Output(uint id, Field field, int index, Unit unit, string quantity, bool component = false)
        {
            channels.Add(new(Core.Channels.Output(id, field), id, false, unit, quantity));
            outputs.Add(new(id, field, index, component));
        }
        for (int i = 0; i < Nodes.Length; ++i)
        {
            var n = Nodes[i];
            if (n.Domain is Domain.Rotational or Domain.Translational)
            {
                matrix[n.Index, n.Index + 1] = 1;
                Output(n.Id, n.Domain == Domain.Rotational ? Field.Angle : Field.Displacement, i, n.Domain == Domain.Rotational ? Unit.Radian : Unit.Meter, n.Domain == Domain.Rotational ? "angle" : "displacement");
                Output(n.Id, n.Domain == Domain.Rotational ? Field.Speed : Field.LinearSpeed, i, n.Domain == Domain.Rotational ? Unit.RadianPerSecond : Unit.MeterPerSecond, n.Domain == Domain.Rotational ? "speed" : "linear_speed");
            }
            else if (n.Domain == Domain.Battery)
            {
                Output(n.Id, Field.StateOfCharge, i, Unit.Fraction, "state_of_charge");
                Output(n.Id, Field.Charge, i, Unit.Coulomb, "remaining_charge");
                Output(n.Id, Field.TerminalVoltage, i, Unit.Volt, "battery_terminal_voltage");
                Output(n.Id, Field.PolarizationVoltage, i, Unit.Volt, "polarization_voltage");
                Output(n.Id, Field.BatteryCurrent, i, Unit.Ampere, "positive_discharge_current");
                Output(n.Id, Field.ChemicalEnergy, i, Unit.Joule, "battery_chemical_energy");
                Output(n.Id, Field.InternalEnergy, i, Unit.Joule, "battery_total_stored_energy");
                Output(n.Id, Field.HeatFlow, i, Unit.Watt, "instantaneous_battery_loss");
            }
            else if(n.Domain is Domain.CompressibleFuel or Domain.RelaxingFuel)
            {
                if(n.Domain==Domain.RelaxingFuel)
                {Output(n.Id,Field.EquilibriumVaporMassFraction,i,Unit.Fraction,"fixed_mass_energy_volume_equilibrium_quality");Output(n.Id,Field.ChemicalAffinity,i,Unit.JoulePerKilogram,"liquid_minus_vapor_chemical_potential");Output(n.Id,Field.EvaporatedFuelMass,i,Unit.Kilogram,"cumulative_positive_net_tick_phase_transfer");Output(n.Id,Field.CondensedFuelMass,i,Unit.Kilogram,"cumulative_negative_net_tick_phase_transfer");Output(n.Id,Field.EntropyProduced,i,Unit.JoulePerKelvin,"cumulative_phase_relaxation_entropy_change");Output(n.Id,Field.MassFlow,i,Unit.KilogramPerSecond,"last_tick_net_phase_transfer_rate");}
                int owner = CompressibleCellOwner[n.Index];
                if (owner >= 0 && Components[owner].Kind == ComponentKind.RelaxingFuelNozzle)
                    Output(n.Id, Field.MeanResidenceTime, i, Unit.Second, "mass_weighted_time_since_nozzle_entry");
                Output(n.Id,Field.Mass,i,Unit.Kilogram,"fuel_mass");Output(n.Id,Field.Density,i,Unit.KilogramPerCubicMeter,"fuel_density");Output(n.Id,Field.Volume,i,Unit.CubicMeter,"rigid_fuel_volume");
                Output(n.Id,Field.Pressure,i,Unit.Pascal,"fuel_pressure");Output(n.Id,Field.Temperature,i,Unit.Kelvin,"fuel_temperature");Output(n.Id,Field.LinearSpeed,i,Unit.MeterPerSecond,"fluid_velocity");
                Output(n.Id,Field.InternalEnergy,i,Unit.Joule,"fluid_internal_energy");Output(n.Id,Field.KineticEnergy,i,Unit.Joule,"fluid_kinetic_energy");Output(n.Id,Field.ChemicalEnergy,i,Unit.Joule,"fuel_chemical_energy");
                Output(n.Id,Field.VaporMass,i,Unit.Kilogram,"fuel_vapor_mass");Output(n.Id,Field.VaporMassFraction,i,Unit.Fraction,"fuel_vapor_mass_fraction");Output(n.Id,Field.Entropy,i,Unit.JoulePerKelvin,"fluid_entropy");Output(n.Id,Field.SoundSpeed,i,Unit.MeterPerSecond,n.Domain==Domain.RelaxingFuel?"frozen_sound_speed":"equilibrium_sound_speed");
            }
            else if (n.Domain == Domain.Fuel)
            {
                Output(n.Id, Field.Pressure, i, Unit.Pascal, "fuel_absolute_pressure");
                Output(n.Id, Field.Temperature, i, Unit.Kelvin, "equilibrium_fuel_temperature");
                Output(n.Id, Field.Mass, i, Unit.Kilogram, "total_fuel_mass");
                Output(n.Id, Field.Volume, i, Unit.CubicMeter, "fuel_vessel_volume");
                Output(n.Id, Field.InternalEnergy, i, Unit.Joule, "fuel_and_elastic_stored_energy");
                Output(n.Id, Field.ElasticEnergy, i, Unit.Joule, "fuel_vessel_elastic_energy");
                Output(n.Id, Field.VaporMass, i, Unit.Kilogram, "fuel_vapor_mass");
                Output(n.Id, Field.VaporMassFraction, i, Unit.Fraction, "fuel_vapor_mass_fraction");
                Output(n.Id, Field.VaporVolumeFraction, i, Unit.Fraction, "fuel_vapor_volume_fraction");
                Output(n.Id, Field.Entropy, i, Unit.JoulePerKelvin, "fuel_entropy");
                Output(n.Id, Field.SpecificEnthalpy, i, Unit.JoulePerKilogram, "fuel_specific_enthalpy");
                Output(n.Id, Field.ChemicalEnergy, i, Unit.Joule, "fuel_chemical_energy");
            }
            else if (n.Domain == Domain.Hydraulic)
            {
                Output(n.Id, Field.Pressure, i, Unit.Pascal, "hydraulic_gauge_pressure");
                Output(n.Id, Field.Volume, i, Unit.CubicMeter, "stored_reference_volume");
                Output(n.Id, Field.InternalEnergy, i, Unit.Joule, "hydraulic_elastic_energy");
            }
            else if (n.Domain == Domain.Gas)
            {
                Output(n.Id, Field.Pressure, i, Unit.Pascal, "gas_pressure");
                Output(n.Id, Field.Temperature, i, Unit.Kelvin, "gas_temperature");
                Output(n.Id, Field.Mass, i, Unit.Kilogram, "gas_mass");
                Output(n.Id, Field.InternalEnergy, i, Unit.Joule, "gas_internal_energy");
                if (TankHeadspaceByNode[i] >= 0) Output(n.Id, Field.Volume, i, Unit.CubicMeter, "tank_headspace_volume");
                else if (FiniteFilmByGas[n.Index] >= 0) Output(n.Id, Field.Volume, i, Unit.CubicMeter, "receiver_accessible_gas_volume");
                if (NodeMixtures[i] is not null)
                {
                    Output(n.Id, Field.FuelMass, i, Unit.Kilogram, "unburned_fuel_mass");
                    Output(n.Id, Field.FreshAirMass, i, Unit.Kilogram, "fresh_air_mass");
                    Output(n.Id, Field.ProductMass, i, Unit.Kilogram, "product_mass");
                    Output(n.Id, Field.ChemicalEnergy, i, Unit.Joule, "chemical_energy");
                }
            }
            else
            {
                heatMatrix[n.Index, n.Index] = n.Storage;
                Output(n.Id, Field.Temperature, i, Unit.Kelvin, "temperature");
            }
        }
        for (int i = 0; i < Components.Length; ++i)
        {
            var c = Components[i];
            if (c.Kind is ComponentKind.FuelRestriction or ComponentKind.FuelHeatLink or ComponentKind.FuelCheckValve)
            {
                bool restriction = c.Kind is ComponentKind.FuelRestriction or ComponentKind.FuelCheckValve;
                if (c.InputChannel != 0) channels.Add(new(c.InputChannel, c.Id, true, Unit.Fraction, "fuel_flow_opening"));
                Output(c.Id, restriction ? Field.MassFlow : Field.HeatFlow, i, restriction ? Unit.KilogramPerSecond : Unit.Watt, restriction ? "last_tick_mean_fuel_mass_flow_a_to_b" : "last_tick_mean_heat_from_wall", true);
                if (restriction)
                {
                    Output(c.Id, Field.VolumeFlow, i, Unit.CubicMeterPerSecond, "last_tick_mean_donor_reference_volume_flow", true);
                    Output(c.Id, Field.TotalFuelDelivered, i, Unit.Kilogram, "net_fuel_mass_a_to_b", true);
                }
                Output(c.Id, Field.TransportEnergy, i, Unit.Joule, restriction ? "net_enthalpy_a_to_b" : "cumulative_heat_from_wall", true);
                Output(c.Id, Field.EntropyProduced, i, Unit.JoulePerKelvin, "cumulative_pair_entropy_change", true);
                continue;
            }
            if(c.Kind==ComponentKind.CompressibleFuelNozzle)
            {
                if(CompressibleNozzles[CompressibleNozzleByComponent[i]].Relaxing)Output(c.Id,Field.TotalVaporDelivered,i,Unit.Kilogram,"cumulative_frozen_vapor_mass_delivered",true);
                if(CompressibleNozzles[CompressibleNozzleByComponent[i]].Mode==FuelDischargePhaseModel.Equilibrium)Output(c.Id,Field.FluxRelativeUncertainty,i,Unit.Fraction,"last_accepted_equilibrium_flux_relative_uncertainty",true);
                Output(c.Id,Field.TotalFuelDelivered,i,Unit.Kilogram,"cumulative_forward_fuel_mass",true);Output(c.Id,Field.TransportEnergy,i,Unit.Joule,"cumulative_stagnation_enthalpy",true);
                Output(c.Id,Field.JetKineticEnergy,i,Unit.Joule,"cumulative_jet_kinetic_energy",true);Output(c.Id,Field.HeatRejected,i,Unit.Joule,"jet_heat_to_finite_wall",true);Output(c.Id,Field.FluidHeat,i,Unit.Joule,"jet_kinetic_energy_to_receiver",true);
                Output(c.Id,Field.JetImpulse,i,Unit.NewtonSecond,"stationary_jet_thermalization_impulse",true);Output(c.Id,Field.EntropyProduced,i,Unit.JoulePerKelvin,"total_pair_entropy_change",true);
                Output(c.Id,Field.MassFlow,i,Unit.KilogramPerSecond,"last_tick_mean_forward_mass_flow",true);Output(c.Id,Field.Force,i,Unit.Newton,"last_tick_mean_jet_momentum_rate",true);
                Output(c.Id,Field.ThroatPressure,i,Unit.Pascal,"last_accepted_throat_pressure",true);Output(c.Id,Field.ExitTemperature,i,Unit.Kelvin,CompressibleNozzles[CompressibleNozzleByComponent[i]].Mode==FuelDischargePhaseModel.Equilibrium?"last_accepted_equilibrium_exit_temperature":"last_accepted_frozen_exit_temperature",true);Output(c.Id,Field.ExitVelocity,i,Unit.MeterPerSecond,CompressibleNozzles[CompressibleNozzleByComponent[i]].Mode==FuelDischargePhaseModel.Equilibrium?"last_accepted_equilibrium_exit_speed":"last_accepted_frozen_exit_speed",true);
                Output(c.Id,Field.Choked,i,Unit.StateCode,CompressibleNozzles[CompressibleNozzleByComponent[i]].Mode==FuelDischargePhaseModel.Equilibrium?"last_accepted_equilibrium_selected_throat_state":"last_accepted_frozen_choking_state",true);Output(c.Id,Field.VaporMassFraction,i,Unit.Fraction,CompressibleNozzles[CompressibleNozzleByComponent[i]].Mode==FuelDischargePhaseModel.Equilibrium?"last_accepted_equilibrium_exit_vapor_fraction":"last_accepted_frozen_vapor_fraction",true);Output(c.Id,Field.Opening,i,Unit.Fraction,"instantaneous_command_times_physical_needle_opening",true);continue;
            }
            if (c.Kind is ComponentKind.EquilibriumFuelDuct or ComponentKind.RelaxingFuelDuct or ComponentKind.RelaxingFuelNozzle)
            {
                if (c.Kind is ComponentKind.RelaxingFuelDuct or ComponentKind.RelaxingFuelNozzle) {Output(c.Id,Field.VaporMassAtA,i,Unit.Kilogram,"net_vapor_mass_from_reservoir_a",true);Output(c.Id,Field.VaporMassAtB,i,Unit.Kilogram,"net_vapor_mass_to_reservoir_b",true);}
                Output(c.Id,Field.MassAtA,i,Unit.Kilogram,"net_mass_from_reservoir_a",true);Output(c.Id,Field.MassAtB,i,Unit.Kilogram,"net_mass_to_reservoir_b",true);
                Output(c.Id,Field.EnergyAtA,i,Unit.Joule,"net_total_energy_from_reservoir_a",true);Output(c.Id,Field.EnergyAtB,i,Unit.Joule,"net_total_energy_to_reservoir_b",true);
                Output(c.Id,Field.FrictionHeat,i,Unit.Joule,"duct_friction_heat",true);Output(c.Id,Field.FluidHeat,i,Unit.Joule,"friction_heat_to_fluid",true);Output(c.Id,Field.HeatRejected,i,Unit.Joule,"friction_heat_to_finite_wall",true);
                Output(c.Id,Field.EntropyProduced,i,Unit.JoulePerKelvin,"duct_total_entropy_change_including_numerical_diffusion",true);Output(c.Id,Field.JetImpulse,i,Unit.NewtonSecond,"stationary_boundary_impulse",true);
                Output(c.Id,Field.MassFlow,i,Unit.KilogramPerSecond,"last_tick_mean_inlet_mass_flow",true);Output(c.Id,Field.Force,i,Unit.Newton,"last_tick_mean_stationary_boundary_force",true);continue;
            }
            if (c.Kind == ComponentKind.FuelInertialPipe)
            {
                Output(c.Id, Field.VolumeFlow, i, Unit.CubicMeterPerSecond, "instantaneous_line_flow", true);
                Output(c.Id, Field.MassFlow, i, Unit.KilogramPerSecond, "last_tick_mean_line_mass_flow", true);
                Output(c.Id, Field.Mass, i, Unit.Kilogram, "line_liquid_inventory", true);
                Output(c.Id, Field.Volume, i, Unit.CubicMeter, "rigid_line_volume", true);
                Output(c.Id, Field.Temperature, i, Unit.Kelvin, "line_temperature", true);
                Output(c.Id, Field.InternalEnergy, i, Unit.Joule, "line_caloric_energy", true);
                Output(c.Id, Field.ChemicalEnergy, i, Unit.Joule, "line_chemical_energy", true);
                Output(c.Id, Field.KineticEnergy, i, Unit.Joule, "line_kinetic_energy", true);
                Output(c.Id, Field.ForwardVolume, i, Unit.CubicMeter, "gross_forward_volume", true);
                Output(c.Id, Field.ReverseVolume, i, Unit.CubicMeter, "gross_reverse_volume", true);
                Output(c.Id, Field.TotalFuelDelivered, i, Unit.Kilogram, "net_fuel_transfer_a_to_b", true);
                Output(c.Id, Field.HydraulicWork, i, Unit.Joule, "line_pressure_work", true);
                Output(c.Id, Field.FrictionHeat, i, Unit.Joule, "line_friction_heat", true);
                Output(c.Id, Field.FluidHeat, i, Unit.Joule, "line_friction_heat_to_fluid", true);
                Output(c.Id, Field.HeatRejected, i, Unit.Joule, "line_friction_heat_to_finite_wall", true);
                Output(c.Id, Field.EnergyAtA, i, Unit.Joule, "net_port_a_energy_out", true);
                Output(c.Id, Field.EnergyAtB, i, Unit.Joule, "net_port_b_energy_in", true);
                Output(c.Id, Field.EntropyProduced, i, Unit.JoulePerKelvin, "line_pair_entropy_change_including_time_discretization", true);
                continue;
            }
            if (c.Kind == ComponentKind.FuelDischarge)
            {
                if (c.InputChannel != 0) channels.Add(new(c.InputChannel, c.Id, true, Unit.Fraction, "nozzle_opening_multiplier"));
                Output(c.Id, Field.MassFlow, i, Unit.KilogramPerSecond, "last_tick_mean_total_fuel_delivery", true);
                Output(c.Id, Field.TotalFuelDelivered, i, Unit.Kilogram, "total_fuel_delivered", true);
                Output(c.Id, Field.TransportEnergy, i, Unit.Joule, "stagnation_enthalpy_from_source", true);
                Output(c.Id, Field.JetKineticEnergy, i, Unit.Joule, "fully_expanded_jet_kinetic_energy", true);
                Output(c.Id, Field.FluidHeat, i, Unit.Joule, "jet_kinetic_heat_to_stationary_wall", true);
                Output(c.Id, Field.JetImpulse, i, Unit.NewtonSecond, "jet_impulse_to_stationary_receiver_wall", true);
                Output(c.Id, Field.Force, i, Unit.Newton, "last_tick_mean_jet_momentum_rate", true);
                Output(c.Id, Field.ThroatPressure, i, Unit.Pascal, "last_accepted_throat_pressure", true);
                Output(c.Id, Field.ExitTemperature, i, Unit.Kelvin, "last_accepted_expanded_jet_temperature", true);
                Output(c.Id, Field.ExitVelocity, i, Unit.MeterPerSecond, "last_accepted_expanded_jet_speed", true);
                Output(c.Id, Field.Choked, i, Unit.StateCode, "last_accepted_frozen_choking_state", true);
                continue;
            }
            if (c.Kind == ComponentKind.CompressibleFuelChamber)
            {
                Output(c.Id, Field.Volume, i, Unit.CubicMeter, "chamber_actual_volume", true);
                Output(c.Id, Field.Torque, i, Unit.NewtonMeter, "last_tick_mean_compressible_pressure_torque", true);
                Output(c.Id, Field.HydraulicPower, i, Unit.Watt, "last_tick_mean_shaft_to_compressible_fuel_power", true);
                Output(c.Id, Field.HydraulicWork, i, Unit.Joule, "net_shaft_to_compressible_fuel_work", true);
                continue;
            }
            if (c.Kind == ComponentKind.FuelChamber)
            {
                Output(c.Id, Field.Volume, i, Unit.CubicMeter, "chamber_geometric_reference_volume", true);
                Output(c.Id, Field.Torque, i, Unit.NewtonMeter, "last_tick_mean_fuel_pressure_torque_at_shaft", true);
                Output(c.Id, Field.HydraulicPower, i, Unit.Watt, "last_tick_mean_shaft_to_fuel_work_rate", true);
                Output(c.Id, Field.HydraulicWork, i, Unit.Joule, "net_shaft_to_fuel_and_elastic_work", true);
                continue;
            }
            var na = Nodes[c.A];
            int a = na.Index, b = c.B < 0 ? -1 : Nodes[c.B].Index;
            if (c.Kind is ComponentKind.Shaft or ComponentKind.LinearSpring)
            {
                int count = b < 0 ? 1 : 2;
                for (int row = 0; row < count; ++row)
                {
                    double directionRow = row == 0 ? 1 : -c.P3;
                    int velocity = (row == 0 ? a : b) + 1;
                    double inertia = Nodes[row == 0 ? c.A : c.B].Storage;
                    ConstantForce[velocity] += directionRow * c.P0 * c.P2 / inertia;
                    for (int col = 0; col < count; ++col)
                    {
                        double factor = directionRow * (col == 0 ? 1 : -c.P3) / inertia;
                        int column = col == 0 ? a : b;
                        matrix[velocity, column] -= factor * c.P0;
                        matrix[velocity, column + 1] -= factor * c.P1;
                    }
                }
                Output(c.Id, c.Kind == ComponentKind.Shaft ? Field.Twist : Field.Displacement, i, c.Kind == ComponentKind.Shaft ? Unit.Radian : Unit.Meter, c.Kind == ComponentKind.Shaft ? "twist" : "relative_deflection", true);
                Output(c.Id, c.Kind == ComponentKind.Shaft ? Field.Torque : Field.Force, i, c.Kind == ComponentKind.Shaft ? Unit.NewtonMeter : Unit.Newton, c.Kind == ComponentKind.Shaft ? "reaction_torque_at_a" : "reaction_force_at_a", true);
                if (c.Kind == ComponentKind.LinearSpring) Output(c.Id, Field.FrictionHeat, i, Unit.Joule, "cumulative_damping_heat", true);
            }
            else if(c.Kind==ComponentKind.LiquidRailReturn)
            {
                Output(c.Id,Field.TotalFuelDelivered,i,Unit.Kilogram,"net_liquid_fuel_returned",true);
                Output(c.Id,Field.ReservoirEnthalpy,i,Unit.Joule,"net_returned_caloric_energy",true);
                Output(c.Id,Field.FuelEnergyIn,i,Unit.Joule,"net_returned_chemical_energy",true);
                Output(c.Id,Field.FluidHeat,i,Unit.Joule,"returned_fluid_heat",true);
                Output(c.Id,Field.MassFlow,i,Unit.KilogramPerSecond,"last_tick_mean_liquid_return_flow",true);
            }
            else if(c.Kind==ComponentKind.LiquidFuelTank)
            {
                Output(c.Id,Field.Mass,i,Unit.Kilogram,"tank_liquid_mass",true);
                Output(c.Id,Field.Volume,i,Unit.CubicMeter,"tank_liquid_volume",true);
                Output(c.Id,Field.Temperature,i,Unit.Kelvin,"tank_liquid_temperature",true);
                Output(c.Id,Field.InternalEnergy,i,Unit.Joule,"tank_caloric_energy",true);
                Output(c.Id,Field.ChemicalEnergy,i,Unit.Joule,"tank_chemical_energy",true);
                Output(c.Id,Field.TankState,i,Unit.StateCode,"tank_state_wet_zero_empty_one",true);
                if (HeadspaceByTank[TankByComponent[i]] >= 0 && TankHeadspaces[HeadspaceByTank[TankByComponent[i]]].Equilibrium is not null)
                {
                    Output(c.Id, Field.EvaporatedFuelMass, i, Unit.Kilogram, "tank_total_net_evaporated_mass", true);
                    Output(c.Id, Field.CondensedFuelMass, i, Unit.Kilogram, "tank_total_net_condensed_mass", true);
                    Output(c.Id, Field.MassFlow, i, Unit.KilogramPerSecond, "tank_last_tick_net_phase_flow", true);
                    Output(c.Id, Field.VaporPartialPressure, i, Unit.Pascal, "tank_fuel_vapor_partial_pressure", true);
                }
                if (FuelFilms[LiquidFuelInjectors[LiquidTanks[TankByComponent[i]].Injector].Film].Phase is not null)
                {
                    Output(c.Id, Field.SaturationPressure, i, Unit.Pascal, "liquid_saturation_pressure", true);
                    Output(c.Id, Field.CavitationMargin, i, Unit.Pascal, "liquid_inlet_pressure_minus_saturation", true);
                    if (HeadspaceByTank[TankByComponent[i]] < 0) Output(c.Id, Field.Pressure, i, Unit.Pascal, "liquid_inlet_absolute_pressure", true);
                }
                if (HeadspaceByTank[TankByComponent[i]] >= 0)
                {
                    Output(c.Id, Field.Pressure, i, Unit.Pascal, "tank_headspace_absolute_pressure", true);
                    Output(c.Id, Field.HydraulicWork, i, Unit.Joule, TankHeadspaces[HeadspaceByTank[TankByComponent[i]]].Equilibrium is null ? "headspace_pressure_work_to_liquid" : "headspace_pump_displacement_work", true);
                    Output(c.Id, Field.FillFraction, i, Unit.Fraction, "tank_liquid_fill_fraction", true);
                }
            }
            else if(c.Kind==ComponentKind.LiquidRailFeed)
            {
                Output(c.Id,Field.TotalFuelDelivered,i,Unit.Kilogram,"net_boundary_liquid_mass_supplied",true);
                Output(c.Id,Field.ReservoirEnthalpy,i,Unit.Joule,"net_boundary_caloric_energy",true);
                Output(c.Id,Field.FuelEnergyIn,i,Unit.Joule,"net_boundary_chemical_energy",true);
                Output(c.Id,Field.MassFlow,i,Unit.KilogramPerSecond,"last_tick_mean_liquid_supply_flow",true);
                if (FuelFilms[LiquidFuelInjectors[LiquidFeeds[FeedByComponent[i]].Injector].Film].Phase is not null)
                {
                    Output(c.Id, Field.Pressure, i, Unit.Pascal, "liquid_inlet_absolute_pressure", true);
                    Output(c.Id, Field.SaturationPressure, i, Unit.Pascal, "liquid_saturation_pressure", true);
                    Output(c.Id, Field.CavitationMargin, i, Unit.Pascal, "liquid_inlet_pressure_minus_saturation", true);
                }
            }
            else if (c.Kind == ComponentKind.HydraulicAtController)
            {
                channels.Add(new(c.InputChannel,c.Id,true,Unit.StateCode,"requested_gear"));
                Output(c.Id,Field.RequestedGear,i,Unit.StateCode,"live_requested_range",true);
                Output(c.Id,Field.ActualGear,i,Unit.StateCode,"confirmed_active_range",true);
                Output(c.Id,Field.ShiftPhase,i,Unit.StateCode,"at_shift_phase",true);
                Output(c.Id,Field.SyncError,i,Unit.RadianPerSecond,"maximum_required_clutch_slip",true);
                Output(c.Id,Field.ControlFault,i,Unit.StateCode,"at_control_fault",true);
                Output(c.Id,Field.SampledPressure,i,Unit.Pascal,"sampled_line_pressure",true);
                Output(c.Id,Field.LockupState,i,Unit.StateCode,"physical_lockup_phase",true);
                for (int route=0;route<AtControllers[AtControllerByComponent[i]].Routes.Length;++route)
                    Output(c.Id,(Field)((int)Field.ActuatorIntegralA+route),i,Unit.Fraction,"pressure_integral_"+(char)('a'+route),true);
            }
            else if (c.Kind == ComponentKind.DualClutchController)
            {
                channels.Add(new(c.InputChannel, c.Id, true, Unit.StateCode, "requested_gear"));
                Output(c.Id, Field.RequestedGear, i, Unit.StateCode, "live_requested_gear", true);
                Output(c.Id, Field.ActualGear, i, Unit.StateCode, "confirmed_active_gear", true);
                Output(c.Id, Field.SelectedOddGear, i, Unit.StateCode, "commanded_odd_selection", true);
                Output(c.Id, Field.SelectedEvenGear, i, Unit.StateCode, "commanded_even_selection", true);
                Output(c.Id, Field.ShiftPhase, i, Unit.StateCode, "dct_shift_phase", true);
                Output(c.Id, Field.SyncError, i, Unit.RadianPerSecond, "target_selector_slip", true);
                Output(c.Id, Field.ControlFault, i, Unit.StateCode, "dct_control_fault", true);
            }
            else if (c.Kind == ComponentKind.Solenoid)
            {
                if (!ControlledInputs.Contains(c.InputChannel)) channels.Add(new(c.InputChannel, c.Id, true, Unit.Volt, "solenoid_voltage"));
                Output(c.Id, Field.Current, i, Unit.Ampere, "solenoid_current", true);
                Output(c.Id, Field.Force, i, Unit.Newton, "last_tick_mean_magnetic_force", true);
                Output(c.Id, Field.InternalEnergy, i, Unit.Joule, "magnetic_energy", true);
                Output(c.Id, Field.CopperHeat, i, Unit.Joule, "copper_heat", true);
                Output(c.Id, Field.SourceWork, i, Unit.Joule, "electrical_supply_work", true);
            }
            else if (c.Kind == ComponentKind.TravelStop)
            {
                Output(c.Id, Field.InternalEnergy, i, Unit.Joule, "elastic_stop_energy", true);
                Output(c.Id, Field.Force, i, Unit.Newton, "instantaneous_stop_reaction", true);
            }
            else if (c.Kind == ComponentKind.NeedleDriver)
            {
                Output(c.Id, Field.CommandVoltage, i, Unit.Volt, "held_needle_voltage", true);
                Output(c.Id, Field.RequestedFuelDose, i, Unit.Kilogram, "last_sample_target_dose", true);
                Output(c.Id, Field.DeliveredFuelDose, i, Unit.Kilogram, "last_sample_delivered_dose", true);
                if (NeedleDrivers[NeedleDriverByComponent[i]].PredictionTicks != 0)
                {
                    Output(c.Id, Field.PredictedFuelMass, i, Unit.Kilogram, "predicted_closure_fuel", true);
                    Output(c.Id, Field.PredictionTicks, i, Unit.StateCode, "closure_prediction_ticks", true);
                    Output(c.Id, Field.DriverState, i, Unit.StateCode, "prediction_cutoff_latched", true);
                    Output(c.Id, Field.ClosingDelayTicks, i, Unit.StateCode, "pending_closing_ticks", true);
                }
            }
            else if (c.Kind is ComponentKind.DcMotor or ComponentKind.BatteryMotor)
            {
                matrix[a + 1, c.Index] += c.P2 / na.Storage;
                matrix[c.Index, a + 1] -= c.P2 / c.P1;
                matrix[c.Index, c.Index] -= c.P0 / c.P1;
                if (!ControlledInputs.Contains(c.InputChannel)) channels.Add(new(c.InputChannel, c.Id, true, c.Kind == ComponentKind.BatteryMotor ? Unit.Fraction : Unit.Volt, c.Kind == ComponentKind.BatteryMotor ? "duty" : "voltage"));
                Output(c.Id, Field.Current, i, Unit.Ampere, "current", true);
                Output(c.Id, Field.Torque, i, Unit.NewtonMeter, "motor_torque", true);
                if (c.Kind == ComponentKind.BatteryMotor) Output(c.Id, Field.TerminalVoltage, i, Unit.Volt, "motor_terminal_voltage", true);
            }
            else if (c.Kind == ComponentKind.ForceSource)
                channels.Add(new(c.InputChannel, c.Id, true, Unit.Newton, "linear_force"));
            else if (c.Kind == ComponentKind.TorqueSource)
                channels.Add(new(c.InputChannel, c.Id, true, Unit.NewtonMeter, "torque"));
            else if (c.Kind is ComponentKind.PressureController or ComponentKind.PressureDutyController)
            {
                bool duty = c.Kind == ComponentKind.PressureDutyController;
                channels.Add(new(c.InputChannel, c.Id, true, Unit.Pascal, "pressure_setpoint"));
                Output(c.Id, Field.SampledPressure, i, Unit.Pascal, "last_sampled_pressure", true);
                Output(c.Id, Field.PressureError, i, Unit.Pascal, "last_sampled_pressure_error", true);
                Output(c.Id, duty ? Field.IntegralDuty : Field.IntegralVoltage, i, duty ? Unit.Fraction : Unit.Volt, duty ? "controller_integral_duty" : "controller_integral_voltage", true);
                Output(c.Id, duty ? Field.CommandDuty : Field.CommandVoltage, i, duty ? Unit.Fraction : Unit.Volt, duty ? "held_motor_duty" : "held_motor_voltage", true);
            }
            else if (c.Kind == ComponentKind.ResistiveLoad)
            {
                if (c.InputChannel != 0) channels.Add(new(c.InputChannel, c.Id, true, Unit.Fraction, "load_opening"));
                Output(c.Id, Field.Current, i, Unit.Ampere, "load_current", true);
                Output(c.Id, Field.TerminalVoltage, i, Unit.Volt, "load_voltage", true);
                Output(c.Id, Field.HeatFlow, i, Unit.Watt, "instantaneous_load_heat", true);
            }
            else if (c.Kind is ComponentKind.HydraulicResistance or ComponentKind.HydraulicOrifice or ComponentKind.HydraulicRelief or ComponentKind.HydraulicSpoolValve)
            {
                if (c.InputChannel != 0 && !ControlledInputs.Contains(c.InputChannel)) channels.Add(new(c.InputChannel, c.Id, true, Unit.Fraction, "opening"));
                Output(c.Id, Field.VolumeFlow, i, Unit.CubicMeterPerSecond, "last_tick_mean_volume_flow_a_to_b", true);
                Output(c.Id, Field.HeatFlow, i, Unit.Watt, "last_tick_mean_hydraulic_loss", true);
                Output(c.Id, Field.FluidHeat, i, Unit.Joule, "cumulative_hydraulic_loss", true);
                if (c.Kind == ComponentKind.HydraulicSpoolValve) Output(c.Id, Field.Opening, i, Unit.Fraction, "instantaneous_metering_opening", true);
            }
            else if (c.Kind == ComponentKind.HydraulicPump)
            {
                Output(c.Id, Field.VolumeFlow, i, Unit.CubicMeterPerSecond, "last_tick_mean_volume_flow_inlet_to_outlet", true);
                Output(c.Id, Field.Torque, i, Unit.NewtonMeter, "last_tick_mean_pump_shaft_reaction", true);
                Output(c.Id, Field.HydraulicPower, i, Unit.Watt, "last_tick_mean_shaft_to_fluid_power", true);
                Output(c.Id, Field.HydraulicWork, i, Unit.Joule, "cumulative_shaft_to_fluid_work", true);
            }
            else if (c.Kind == ComponentKind.HydraulicPiston)
            {
                Output(c.Id, Field.Force, i, Unit.Newton, "instantaneous_pressure_force", true);
                Output(c.Id, Field.ClampForce, i, Unit.Newton, "instantaneous_pad_contact_force", true);
                Output(c.Id, Field.InternalEnergy, i, Unit.Joule, "pad_and_stop_energy", true);
            }
            else if (c.Kind == ComponentKind.TorqueConverter)
            {
                Output(c.Id, Field.Torque, i, Unit.NewtonMeter, "last_tick_mean_pump_torque", true);
                Output(c.Id, Field.TorqueAtB, i, Unit.NewtonMeter, "last_tick_mean_turbine_torque", true);
                Output(c.Id, Field.TorqueAtC, i, Unit.NewtonMeter, "last_tick_mean_stator_torque", true);
                Output(c.Id, Field.HeatFlow, i, Unit.Watt, "last_tick_mean_fluid_heat_power", true);
                Output(c.Id, Field.FluidHeat, i, Unit.Joule, "cumulative_fluid_heat", true);
                Output(c.Id, Field.SpeedRatio, i, Unit.Fraction, "follower_to_driver_speed_ratio", true);
                Output(c.Id, Field.ConverterDrive, i, Unit.StateCode, "converter_drive", true);
            }
            else if (c.Kind is ComponentKind.IdealGear or ComponentKind.PlanetaryGear or ComponentKind.DoublePinionPlanetaryGear or ComponentKind.CarrierGear)
            {
                Output(c.Id, Field.SlipSpeed, i, Unit.RadianPerSecond, "gear_constraint_speed_error", true);
                Output(c.Id, Field.ConstraintError, i, Unit.Radian, "gear_phase_error_from_initial", true);
                Output(c.Id, Field.Torque, i, Unit.NewtonMeter, "last_tick_mean_torque_at_a", true);
                Output(c.Id, Field.TorqueAtB, i, Unit.NewtonMeter, "last_tick_mean_torque_at_b", true);
                if (c.C >= 0) Output(c.Id, Field.TorqueAtC, i, Unit.NewtonMeter, "last_tick_mean_torque_at_c", true);
            }
            else if (c.Kind is ComponentKind.Clutch or ComponentKind.HydraulicClutch or ComponentKind.PistonClutch)
            {
                if (c.InputChannel != 0 && !ControlledInputs.Contains(c.InputChannel)) channels.Add(new(c.InputChannel, c.Id, true, Unit.Fraction, "engagement"));
                Output(c.Id, Field.SlipSpeed, i, Unit.RadianPerSecond, "relative_slip_speed", true);
                Output(c.Id, Field.ClutchMode, i, Unit.StateCode, "clutch_mode", true);
                Output(c.Id, Field.Torque, i, Unit.NewtonMeter, "last_tick_mean_torque_at_a", true);
                Output(c.Id, Field.HeatFlow, i, Unit.Watt, "last_tick_mean_friction_power", true);
                Output(c.Id, Field.FrictionHeat, i, Unit.Joule, "cumulative_friction_heat", true);
                if (c.Kind == ComponentKind.HydraulicClutch)
                {
                    Output(c.Id, Field.ClampForce, i, Unit.Newton, "current_clamp_force", true);
                    Output(c.Id, Field.StaticCapacity, i, Unit.NewtonMeter, "current_static_capacity", true);
                    Output(c.Id, Field.SlidingCapacity, i, Unit.NewtonMeter, "current_sliding_capacity", true);
                }
                if (c.Kind == ComponentKind.PistonClutch)
                {
                    Output(c.Id, Field.ClampForce, i, Unit.Newton, "current_pad_contact_force", true);
                    Output(c.Id, Field.StaticCapacity, i, Unit.NewtonMeter, "current_contact_static_capacity", true);
                    Output(c.Id, Field.SlidingCapacity, i, Unit.NewtonMeter, "current_contact_sliding_capacity", true);
                }
            }
            else if (c.Kind == ComponentKind.ThermalLink)
            {
                double gh = Dt * c.P0;
                heatMatrix[a, a] += gh;
                if (b < 0) AmbientForce[a] += gh * c.P1;
                else { heatMatrix[a, b] -= gh; heatMatrix[b, a] -= gh; heatMatrix[b, b] += gh; }
                if (HeatConductance is not null)
                {
                    HeatConductance[a, a] += c.P0;
                    if (b >= 0) { HeatConductance[a, b] -= c.P0; HeatConductance[b, a] -= c.P0; HeatConductance[b, b] += c.P0; }
                }
            }
            else if (c.Kind is ComponentKind.FuelFilm or ComponentKind.FiniteFuelFilm)
            {
                Output(c.Id,Field.Mass,i,Unit.Kilogram,"remaining_liquid_fuel",true);Output(c.Id,Field.Temperature,i,Unit.Kelvin,"film_temperature",true);
                Output(c.Id,Field.InternalEnergy,i,Unit.Joule,"liquid_phase_thermal_energy",true);Output(c.Id,Field.ChemicalEnergy,i,Unit.Joule,"liquid_chemical_energy",true);
                Output(c.Id,Field.EvaporatedFuelMass,i,Unit.Kilogram,"total_evaporated_fuel",true);Output(c.Id,Field.MassFlow,i,Unit.KilogramPerSecond,FuelFilms[FilmByComponent[i]].Phase is null ? "last_tick_mean_vaporized_fuel_flow" : "last_tick_mean_net_evaporated_fuel_flow",true);
                Output(c.Id,Field.FilmWallHeat,i,Unit.Joule,"heat_from_wall",true);Output(c.Id,Field.HeatFlow,i,Unit.Watt,"instantaneous_wall_heat_draw",true);
                if (FuelFilms[FilmByComponent[i]].FiniteVolume is not null)
                    Output(c.Id, Field.Volume, i, Unit.CubicMeter, "receiver_liquid_displacement_volume", true);
                if (FuelFilms[FilmByComponent[i]].Phase is not null)
                {
                    Output(c.Id, Field.CondensedFuelMass, i, Unit.Kilogram, "total_condensed_fuel", true);
                    Output(c.Id, Field.VaporPartialPressure, i, Unit.Pascal, "fuel_vapor_partial_pressure", true);
                }
            }
            else if (c.Kind == ComponentKind.LiquidFuelInjector)
            {
                channels.Add(new(c.InputChannel, c.Id, true, Unit.Kilogram, "liquid_fuel_dose_per_cycle"));
                Output(c.Id, Field.Mass, i, Unit.Kilogram, "remaining_rail_liquid", true);
                Output(c.Id, Field.Pressure, i, Unit.Pascal, "liquid_rail_pressure", true);
                if (FuelFilms[LiquidFuelInjectors[LiquidInjectorByComponent[i]].Film].Phase is not null)
                {
                    Output(c.Id, Field.SaturationPressure, i, Unit.Pascal, "liquid_saturation_pressure", true);
                    Output(c.Id, Field.CavitationMargin, i, Unit.Pascal, "rail_pressure_minus_saturation", true);
                }
                Output(c.Id, Field.Temperature, i, Unit.Kelvin, "liquid_supply_temperature", true);
                Output(c.Id, Field.InternalEnergy, i, Unit.Joule, "liquid_rail_thermal_and_pressure_energy", true);
                Output(c.Id, Field.ChemicalEnergy, i, Unit.Joule, "liquid_rail_chemical_energy", true);
                Output(c.Id, Field.Volume, i, Unit.CubicMeter, "remaining_rail_liquid_volume", true);
                Output(c.Id, Field.Opening, i, Unit.Fraction, "current_liquid_metering_window", true);
                Output(c.Id, Field.MassFlow, i, Unit.KilogramPerSecond, "last_tick_mean_liquid_delivery", true);
                Output(c.Id, Field.RequestedFuelDose, i, Unit.Kilogram, "sampled_liquid_cycle_dose", true);
                Output(c.Id, Field.DeliveredFuelDose, i, Unit.Kilogram, "delivered_liquid_cycle_dose", true);
                Output(c.Id, Field.TotalFuelDelivered, i, Unit.Kilogram, "total_delivered_liquid", true);
                Output(c.Id, Field.SourceWork, i, Unit.Joule, "released_rail_pressure_work", true);
                Output(c.Id, Field.HydraulicWork, i, Unit.Joule, "receiver_pressure_boundary_work", true);
                Output(c.Id, Field.FluidHeat, i, Unit.Joule, "liquid_nozzle_heat", true);
            }
            else if (c.Kind == ComponentKind.GasFuelInjector)
            {
                channels.Add(new(c.InputChannel, c.Id, true, Unit.Kilogram, "fuel_dose_per_cycle"));
                Output(c.Id, Field.Opening, i, Unit.Fraction, "current_metering_window", true);
                Output(c.Id, Field.MassFlow, i, Unit.KilogramPerSecond, "last_tick_mean_delivered_fuel_flow", true);
                Output(c.Id, Field.RequestedFuelDose, i, Unit.Kilogram, "sampled_cycle_fuel_dose", true);
                Output(c.Id, Field.DeliveredFuelDose, i, Unit.Kilogram, "delivered_cycle_fuel_dose", true);
                Output(c.Id, Field.TotalFuelDelivered, i, Unit.Kilogram, "total_delivered_fuel", true);
            }
            else if (c.Kind == ComponentKind.GasOrifice)
            {
                if (c.InputChannel != 0) channels.Add(new(c.InputChannel, c.Id, true, Unit.Fraction, Valves[i] is null ? "opening" : "peak_opening"));
                Output(c.Id, Field.MassFlow, i, Unit.KilogramPerSecond, "mass_flow_a_to_b", true);
                if (Valves[i] is not null) Output(c.Id, Field.Opening, i, Unit.Fraction, "effective_opening", true);
            }
            else if (c.Kind == ComponentKind.GasHeatLink)
                Output(c.Id, Field.HeatFlow, i, Unit.Watt, "heat_flow_gas_to_wall", true);
            else if (c.Kind == ComponentKind.PremixedCombustion)
            {
                if (c.InputChannel != 0) channels.Add(new(c.InputChannel, c.Id, true, Unit.Fraction, "burn_multiplier"));
                Output(c.Id, Field.FuelBurned, i, Unit.Kilogram, "fuel_burned", true);
                Output(c.Id, Field.HeatReleased, i, Unit.Joule, "heat_released", true);
                Output(c.Id, Field.BurnFrontier, i, Unit.Radian, "burn_frontier_angle", true);
            }
            else if (c.Kind == ComponentKind.GasPiston)
            {
                Output(c.Id, Field.Volume, i, Unit.CubicMeter, "linear_gas_volume", true);
                Output(c.Id, Field.Force, i, Unit.Newton, "gas_force_at_slider", true);
                Output(c.Id, Field.SourceWork, i, Unit.Joule, "reference_pressure_work", true);
            }
            else if (c.Kind == ComponentKind.GasCylinder)
            {
                Output(c.Id, Field.Volume, i, Unit.CubicMeter, "cylinder_volume", true);
                Output(c.Id, Field.PistonDisplacement, i, Unit.Meter, "piston_displacement_from_tdc", true);
                Output(c.Id, Field.Torque, i, Unit.NewtonMeter, "gas_torque_at_crank", true);
            }
            else if (c.Kind == ComponentKind.SealedCylinder)
            {
                Output(c.Id, Field.Pressure, i, Unit.Pascal, "cylinder_pressure", true);
                Output(c.Id, Field.Temperature, i, Unit.Kelvin, "gas_temperature", true);
                Output(c.Id, Field.Volume, i, Unit.CubicMeter, "cylinder_volume", true);
                Output(c.Id, Field.Mass, i, Unit.Kilogram, "trapped_gas_mass", true);
                Output(c.Id, Field.InternalEnergy, i, Unit.Joule, "gas_internal_energy", true);
                Output(c.Id, Field.PistonDisplacement, i, Unit.Meter, "piston_displacement_from_tdc", true);
                Output(c.Id, Field.Torque, i, Unit.NewtonMeter, "gas_torque_at_crank", true);
            }
        }
        if (HasBatteries)
        {
            ElectricalBaseRates = (double[,])matrix.Clone(); ElectricalBaseForce = (double[])ConstantForce.Clone();
            BatteryCircuit.Assemble(this, matrix, ConstantForce, Components.Select(c => c.InitialInput).ToArray());
        }
        if (HasClutches || HasBatteries) DynamicRates = (double[,])matrix.Clone();
        for (int row = 0; row < dynamics; ++row)
            for (int col = 0; col < dynamics; ++col)
                matrix[row, col] = (row == col ? 1 : 0) - 0.5 * Dt * matrix[row, col];
        foreach (Field field in new[] { Field.SourceWork, Field.HeatRejected, Field.StoredEnergyChange, Field.EnergyResidual })
            Output(0, field, -1, Unit.Joule, field.ToString());
        if (gas > 0 || HasEquilibriumFuelNetwork || CompressibleFuels.Length != 0)
        {
            Output(0, Field.ReservoirEnthalpy, -1, Unit.Joule, "reservoir_enthalpy");
            Output(0, Field.MassResidual, -1, Unit.Kilogram, "mass_residual");
        }
        if(HasRelaxingFuel)Output(0,Field.VaporMassResidual,-1,Unit.Kilogram,"relaxing_fuel_vapor_mass_balance");
        if (HasPremixedGas || HasEquilibriumFuelNetwork || CompressibleFuels.Length != 0)
        {
            Output(0, Field.ChemicalEnergy, -1, Unit.Joule, "chemical_energy");
            Output(0, Field.FuelEnergyIn, -1, Unit.Joule, "net_fuel_energy_in");
            Output(0, Field.FuelResidual, -1, Unit.Kilogram, "fuel_residual");
            Output(0, Field.FreshAirResidual, -1, Unit.Kilogram, "fresh_air_residual");
        }
        if (HasHydraulics)
        {
            Output(0, Field.HydraulicVolumeIn, -1, Unit.CubicMeter, "net_hydraulic_reference_volume_in");
            Output(0, Field.HydraulicVolumeResidual, -1, Unit.CubicMeter, "hydraulic_reference_volume_residual");
            Output(0, Field.HydraulicWork, -1, Unit.Joule, "hydraulic_boundary_work");
        }
        Outputs = outputs.ToArray();
        Channels = Array.AsReadOnly(channels.ToArray());
        Require(ConstantForce.All(Numeric.Finite) && AmbientForce.All(Numeric.Finite), DiagnosticCode.Solver,
            0, "forcing", "Compiled force overflows binary64.");
        Dynamics = new(matrix); Thermal = new(heatMatrix);
        if (HasGears) Gears = new(this);
        if (Cylinders.Any(c => c is not null) || GasCylinders.Any(c => c is not null) || HasFuelChambers || HasCompressibleFuelChambers) CylinderCoupling = new(this);
        if (HasConverters || HasCoupledHydraulics || HasGasPistons || HasSolenoids || HasTravelStops) ConverterCoupling = new(this);
        if (GasCount > 0) Gas = new(this);
        Fingerprint = ComputeFingerprint();
        _ = CreateSimulation(); // Validate initial energy and derived observables before publishing.
    }

    private ulong ComputeFingerprint()
    {
        ulong h = Numeric.Hash(14695981039346656037UL, 1UL);
        h = Numeric.Hash(h, CylinderCoupling is null ? 2UL : 3UL); // Preserve existing linear asset fingerprints.
        if (GasCount > 0) h = Numeric.Hash(h, 4UL);
        if (HasEquilibriumFuelNetwork) h = Numeric.Hash(h, 36UL);
        if (HasFuelChambers || Components.Any(c => c.Kind == ComponentKind.FuelCheckValve)) h = Numeric.Hash(h, 37UL);
        if (HasFiniteFuelReceivers) h = Numeric.Hash(h, 38UL);
        if (HasFuelDischarge) h = Numeric.Hash(h, 39UL);
        if (HasFuelPipes) h = Numeric.Hash(h, 40UL);
        if (CompressibleFuels.Length != 0) h = Numeric.Hash(h, 41UL);
        if (HasCompressibleFuelChambers) h = Numeric.Hash(h, 42UL);
        if (HasCompressibleFuelNozzles) h = Numeric.Hash(h, 43UL);
        if (HasEquilibriumFuelNozzles) h = Numeric.Hash(h, 44UL);
        if (HasRelaxingFuel) h = Numeric.Hash(h, 45UL);
        if (HasRelaxingFuelBoundaries) h = Numeric.Hash(h, 46UL);
        if (HasResolvedFuelNozzles) h = Numeric.Hash(h, 47UL);
        if (HasMovingGas) h = Numeric.Hash(h, 5UL);
        if (HasValveTiming) h = Numeric.Hash(h, 6UL);
        if (HasPremixedGas) h = Numeric.Hash(h, 7UL);
        if (HasClutches) h = Numeric.Hash(h, 8UL);
        if (HasGears) h = Numeric.Hash(h, 9UL);
        if (HasConverters) h = Numeric.Hash(h, 10UL);
        if (HasHydraulics) h = Numeric.Hash(h, 11UL);
        if (HasPumps || Components.Any(c => c.Kind == ComponentKind.HydraulicRelief)) h = Numeric.Hash(h, 12UL);
        if (HasPressureControllers) h = Numeric.Hash(h, 13UL);
        if (HasBatteries) h = Numeric.Hash(h, 14UL);
        if (PressureControllers.Any(c => c.Duty)) h = Numeric.Hash(h, 15UL);
        if (HasPistons || Nodes.Any(n => n.Domain == Domain.Translational)) h = Numeric.Hash(h, 16UL);
        if (HasSpoolValves) h = Numeric.Hash(h, 17UL);
        if (HasGasPistons) h = Numeric.Hash(h, 18UL);
        if (HasFuelInjectors) h = Numeric.Hash(h, 19UL);
        if (HasFuelFilms) h=Numeric.Hash(h,20UL);
        if (HasLiquidFuelInjectors) h = Numeric.Hash(h, 21UL);
        if (HasSolenoids || HasTravelStops) h = Numeric.Hash(h, 22UL);
        if (HasNeedleInjectors) h = Numeric.Hash(h, 23UL);
        if (NeedleDrivers.Length != 0) h = Numeric.Hash(h, 24UL);
        if (HasClosurePrediction) h = Numeric.Hash(h, 25UL);
        if (HasLiquidFeeds) h = Numeric.Hash(h,30UL);
        if (HasLiquidTanks) h = Numeric.Hash(h,31UL);
        if (HasTankHeadspaces) h = Numeric.Hash(h, 33UL);
        if (HasEquilibriumFuelFilms) h = Numeric.Hash(h, 34UL);
        if (HasEquilibriumTanks) h = Numeric.Hash(h, 35UL);
        if (HasLiquidReturns) h = Numeric.Hash(h,32UL);
        if (AtControllers.Length != 0) h = Numeric.Hash(h, 29UL);
        if (DctControllers.Length != 0) h = Numeric.Hash(h, 26UL);
        if (Components.Any(c => c.Kind == ComponentKind.CarrierGear)) h = Numeric.Hash(h, 28UL);
        if (Components.Any(c => c.Kind == ComponentKind.DoublePinionPlanetaryGear)) h = Numeric.Hash(h, 27UL);
        h = Numeric.Hash(h, StepNanoseconds);
        h = Numeric.Hash(h, (ulong)NodeCount); h = Numeric.Hash(h, (ulong)ComponentCount);
        foreach (var n in Nodes)
        {
            h = Numeric.Hash(h, (ulong)n.Id); h = Numeric.Hash(h, (ulong)n.Domain);
            h = Numeric.Hash(h, n.Storage); h = Numeric.Hash(h, n.Initial); h = Numeric.Hash(h, n.Position);
        }
        foreach (var composition in NodeGases)
            if (composition is not null)
            {
                h = Numeric.Hash(h, composition.GasConstantJoulePerKilogramKelvin);
                h = Numeric.Hash(h, composition.Gamma);
            }
        foreach (var c in Components)
        {
            h = Numeric.Hash(h, (ulong)c.Id); h = Numeric.Hash(h, (ulong)c.Kind);
            h = Numeric.Hash(h, unchecked((ulong)c.A)); h = Numeric.Hash(h, unchecked((ulong)c.B));
            h = Numeric.Hash(h, unchecked((ulong)c.Heat)); h = Numeric.Hash(h, c.InputChannel);
            h = Numeric.Hash(h, c.InitialInput); h = Numeric.Hash(h, c.P0); h = Numeric.Hash(h, c.P1);
            h = Numeric.Hash(h, c.P2); h = Numeric.Hash(h, c.P3);
            if (c.Kind is ComponentKind.IdealGear or ComponentKind.PlanetaryGear or ComponentKind.DoublePinionPlanetaryGear or ComponentKind.CarrierGear or ComponentKind.HydraulicPump or ComponentKind.HydraulicPiston) h = Numeric.Hash(h, unchecked((ulong)c.C));
        }
        foreach (var cylinder in Cylinders)
            if (cylinder is not null)
                foreach (double parameter in cylinder.Parameters) h = Numeric.Hash(h, parameter);
        foreach(var film in FuelFilms){h=Numeric.Hash(h,film.InitialMass);h=Numeric.Hash(h,film.Initial.ThermalEnergyJoules);h=Numeric.Hash(h,film.Law.LiquidSpecificHeatJoulesPerKilogramKelvin);h=Numeric.Hash(h,film.Law.SaturationTemperatureKelvin);h=Numeric.Hash(h,film.Law.LatentInternalEnergyJoulesPerKilogram);}
        foreach (var film in FuelFilms) if (film.FiniteVolume is { } finite)
        { h = Numeric.Hash(h, (ulong)Components[film.Component].Id); h = Numeric.Hash(h, finite.DensityKilogramsPerCubicMeter); }
        foreach (var film in FuelFilms) if (film.Phase is { } phase)
        { h=Numeric.Hash(h,(ulong)Components[film.Component].Id);h=Numeric.Hash(h,phase.ReferencePressurePascals);h=Numeric.Hash(h,phase.MinimumTemperatureKelvin);h=Numeric.Hash(h,phase.MaximumTemperatureKelvin); }
        foreach (var injector in LiquidFuelInjectors)
        {
            h = Numeric.Hash(h, (ulong)Components[FuelFilms[injector.Film].Component].Id);
            h = Numeric.Hash(h, (ulong)Nodes.First(n => n.Index == injector.Meter.Crank && n.Domain == Domain.Rotational).Id);
            h = Numeric.Hash(h, injector.Meter.Profile.CycleAngleRadians); h = Numeric.Hash(h, injector.Meter.Profile.StartAngleRadians);
            h = Numeric.Hash(h, injector.Meter.Profile.DurationAngleRadians); h = Numeric.Hash(h, injector.Meter.Profile.MaximumDoseKilograms);
            h = Numeric.Hash(h, injector.Rail.InitialMassKilograms); h = Numeric.Hash(h, injector.Rail.InitialPressurePascals);
            h = Numeric.Hash(h, injector.Rail.DensityKilogramsPerCubicMeter); h = Numeric.Hash(h, injector.Rail.ComplianceCubicMetersPerPascal);
            h = Numeric.Hash(h, injector.SupplyTemperature);
            if (injector.Needle is { } needle)
            {
                h = Numeric.Hash(h, (ulong)Nodes.First(n => n.Domain == Domain.Translational && n.Index == needle.Position).Id);
                h = Numeric.Hash(h, needle.Closed); h = Numeric.Hash(h, needle.Open);
            }
        }
        foreach (var coil in Solenoids) { h = Numeric.Hash(h, coil.Law.ReferencePositionMeters); h = Numeric.Hash(h, coil.InitialFlux); }
        foreach (var stop in TravelStops)
        { h = Numeric.Hash(h, stop.Law.MinimumPositionMeters); h = Numeric.Hash(h, stop.Law.MaximumPositionMeters); h = Numeric.Hash(h, stop.Law.StiffnessNewtonsPerMeter); }
        foreach (var driver in NeedleDrivers)
        { h = Numeric.Hash(h, (ulong)Components[LiquidFuelInjectors[driver.Injector].Component].Id); h = Numeric.Hash(h, (ulong)Components[Solenoids[driver.Solenoid].Component].Id); h = Numeric.Hash(h, driver.Period); h = Numeric.Hash(h, driver.Voltage); if (driver.PredictionTicks != 0) h = Numeric.Hash(h, (ulong)driver.PredictionTicks * StepNanoseconds); }
        foreach (var controller in DctControllers)
        {
            h = Numeric.Hash(h, (ulong)Nodes.First(n => n.Domain == Domain.Rotational && n.Index == controller.Vehicle).Id);
            h = Numeric.Hash(h, (ulong)Components[controller.Odd].Id); h = Numeric.Hash(h, (ulong)Components[controller.Even].Id);
            foreach (int selector in controller.Selectors) h = Numeric.Hash(h, (ulong)Components[selector].Id);
            h = Numeric.Hash(h, controller.Period); h = Numeric.Hash(h, controller.Release); h = Numeric.Hash(h, controller.Engage); h = Numeric.Hash(h, controller.Timeout);
            h = Numeric.Hash(h, controller.Tolerance); h = Numeric.Hash(h, controller.DirectionLimit);
        }
        foreach(var f in CompressibleFuels)if(f.Relaxation is {} law){h=Numeric.Hash(h,law.RelaxationTimeNanoseconds);h=Numeric.Hash(h,f.Initial.VaporMassFraction);}
        foreach (var f in CompressibleFuels)
        {
            var law=f.Law;var m=law.Material;h=Numeric.Hash(h,law.ReferenceLiquidDensityKilogramsPerCubicMeter);h=Numeric.Hash(h,law.LiquidBulkModulusPascals);h=Numeric.Hash(h,law.MaximumPressurePascals);
            h=Numeric.Hash(h,m.Caloric.LiquidSpecificHeatJoulesPerKilogramKelvin);h=Numeric.Hash(h,m.Caloric.VaporSpecificHeatJoulesPerKilogramKelvin);h=Numeric.Hash(h,m.Caloric.SaturationTemperatureKelvin);h=Numeric.Hash(h,m.Caloric.LatentInternalEnergyJoulesPerKilogram);
            h=Numeric.Hash(h,m.GasConstantJoulesPerKilogramKelvin);h=Numeric.Hash(h,m.ReferencePressurePascals);h=Numeric.Hash(h,m.MinimumTemperatureKelvin);h=Numeric.Hash(h,m.MaximumTemperatureKelvin);h=Numeric.Hash(h,f.HeatingValue);h=Numeric.Hash(h,f.Velocity);
        }
        foreach (var d in FuelDucts)
        {
            foreach (int port in d.Ports) h = Numeric.Hash(h, (ulong)Nodes[CompressibleFuels[port].Node].Id);
            if (d.FaceAreas is { } areas)
                foreach (double area in areas) h = Numeric.Hash(h, area);
            else h = Numeric.Hash(h, d.MaxArea);
            h = Numeric.Hash(h, d.Linear);
            h = Numeric.Hash(h, d.Quadratic);
            h = Numeric.Hash(h, d.FluidFraction);
        }
        foreach (var pipe in FuelPipes)
        {
            h = Numeric.Hash(h, pipe.Length); h = Numeric.Hash(h, pipe.Area); h = Numeric.Hash(h, pipe.Linear); h = Numeric.Hash(h, pipe.Quadratic);
            h = Numeric.Hash(h, pipe.FluidFraction); h = Numeric.Hash(h, pipe.InitialFlow); h = Numeric.Hash(h, pipe.InitialTemperature);
        }
        foreach (var discharge in FuelDischarges)
        {
            h = Numeric.Hash(h, (ulong)Components[FuelFilms[discharge.Film].Component].Id); h = Numeric.Hash(h, discharge.WallFraction);
            if (discharge.Needle is { } needle)
            { h = Numeric.Hash(h, (ulong)needle.Position); h = Numeric.Hash(h, needle.Closed); h = Numeric.Hash(h, needle.Open); }
        }
        foreach (var n in CompressibleNozzles)
        {h=Numeric.Hash(h,n.Law.AreaSquareMeters);h=Numeric.Hash(h,n.Law.DischargeCoefficient);h=Numeric.Hash(h,n.WallFraction);h=Numeric.Hash(h,(ulong)n.Mode);if(n.Needle is {} needle){h=Numeric.Hash(h,(ulong)needle.Position);h=Numeric.Hash(h,needle.Closed);h=Numeric.Hash(h,needle.Open);}}
        foreach (var chamber in CompressibleChambers)
        { h = Numeric.Hash(h, chamber.Geometry.MinimumReferenceVolumeCubicMeters); h = Numeric.Hash(h, chamber.Geometry.SweptVolumeCubicMeters); h = Numeric.Hash(h, chamber.Geometry.PhaseRadians); }
        foreach (var chamber in FuelChambers)
        {
            h = Numeric.Hash(h, chamber.Geometry.MinimumReferenceVolumeCubicMeters); h = Numeric.Hash(h, chamber.Geometry.SweptVolumeCubicMeters);
            h = Numeric.Hash(h, chamber.Geometry.PhaseRadians);
        }
        foreach (var volume in FuelVolumes)
        {
            var law = volume.Law; var material = law.Material; var caloric = material.Caloric;
            foreach (double value in new[] { law.ComplianceCubicMetersPerPascal, law.LiquidDensityKilogramsPerCubicMeter, law.MaximumPressurePascals,
                material.GasConstantJoulesPerKilogramKelvin, caloric.VaporSpecificHeatJoulesPerKilogramKelvin, caloric.LiquidSpecificHeatJoulesPerKilogramKelvin,
                caloric.SaturationTemperatureKelvin, caloric.LatentInternalEnergyJoulesPerKilogram, material.ReferencePressurePascals,
                material.MinimumTemperatureKelvin, material.MaximumTemperatureKelvin, volume.HeatingValue }) h = Numeric.Hash(h, value);
        }
        foreach(var feed in LiquidFeeds) { h=Numeric.Hash(h,(ulong)Components[LiquidFuelInjectors[feed.Injector].Component].Id);h=Numeric.Hash(h,(ulong)Components[feed.Pump].Id);h=Numeric.Hash(h,feed.SourceTemperature); }
        foreach(var route in LiquidReturns) {h=Numeric.Hash(h,(ulong)Components[LiquidFeeds[route.Feed].Component].Id);h=Numeric.Hash(h,(ulong)Components[route.Valve].Id);h=Numeric.Hash(h,route.HeatFraction);}
        foreach(var tank in LiquidTanks) { h=Numeric.Hash(h,(ulong)Components[LiquidFuelInjectors[tank.Injector].Component].Id);h=Numeric.Hash(h,tank.InitialMass);h=Numeric.Hash(h,tank.InitialTemperature); }
        foreach (var headspace in TankHeadspaces)
        { h = Numeric.Hash(h, (ulong)Components[LiquidTanks[headspace.Tank].Component].Id); h = Numeric.Hash(h, (ulong)Nodes[Gas!.NodeIndex[headspace.Gas]].Id); h = Numeric.Hash(h, headspace.Geometry.CapacityCubicMeters); }
        foreach (var head in TankHeadspaces) if (head.Equilibrium is not null) h=Numeric.Hash(h,(ulong)Components[LiquidTanks[head.Tank].Component].Id);
        foreach(var feed in LiquidFeeds) if(feed.Tank>=0)h=Numeric.Hash(h,(ulong)Components[LiquidTanks[feed.Tank].Component].Id);
        foreach (var at in AtControllers)
        {
            h = Numeric.Hash(h,(ulong)Nodes.First(n=>n.Index==at.Vehicle&&n.Domain==Domain.Rotational).Id);
            h = Numeric.Hash(h,(ulong)Nodes.First(n=>n.Index==at.Supply&&n.Domain==Domain.Hydraulic).Id);
            foreach (var route in at.Routes) { h=Numeric.Hash(h,(ulong)Components[route.Clutch].Id); h=Numeric.Hash(h,(ulong)Components[route.Fill].Id); h=Numeric.Hash(h,(ulong)Components[route.Drain].Id); }
            foreach (ulong time in new[]{at.Period,at.ReleaseTimeout,at.ApplyTimeout,at.SupplyTimeout,at.LockupDwell}) h=Numeric.Hash(h,time);
            foreach (double value in new[]{at.ApplyPressure,at.PressureTolerance,at.MinimumSupply,at.ReleaseForce,at.ApplyForce,at.Kp,at.Ki,at.SyncTolerance,at.DirectionLimit,at.LockupLimit,at.UnlockLimit,at.LockupMinimumSpeed}) h=Numeric.Hash(h,value);
            h=Numeric.Hash(h,(ulong)at.LockupMinimumRange);
        }
        foreach (var injector in FuelInjectors)
        { h = Numeric.Hash(h, (ulong)Nodes.First(n => n.Index == injector.Crank && n.Domain == Domain.Rotational).Id); h = Numeric.Hash(h, injector.Profile.CycleAngleRadians); h = Numeric.Hash(h, injector.Profile.StartAngleRadians); h = Numeric.Hash(h, injector.Profile.DurationAngleRadians); h = Numeric.Hash(h, injector.Profile.MaximumDoseKilograms); }
        foreach (var piston in GasPistons) if (piston is not null)
        { h = Numeric.Hash(h, piston.AreaSquareMeters); h = Numeric.Hash(h, piston.ReferenceVolumeCubicMeters); h = Numeric.Hash(h, piston.ReferencePositionMeters); h = Numeric.Hash(h, piston.ReferencePressurePascals); h = Numeric.Hash(h, unchecked((ulong)piston.CompressionDirection)); }
        foreach (var cylinder in GasCylinders)
            if (cylinder is not null)
                foreach (double parameter in cylinder.Parameters) h = Numeric.Hash(h, parameter);
        for (int i = 0; i < Valves.Length; ++i)
            if (Valves[i] is { } valve)
            {
                h = Numeric.Hash(h, (ulong)Components[i].Id); h = Numeric.Hash(h, (ulong)valve.CrankNode);
                h = Numeric.Hash(h, valve.Profile.CycleAngleRadians); h = Numeric.Hash(h, valve.Profile.OpenAngleRadians);
                h = Numeric.Hash(h, valve.Profile.DurationAngleRadians);
            }
        for (int i = 0; i < Nodes.Length; ++i)
            if (NodeMixtures[i] is { } mixture)
            {
                h = Numeric.Hash(h, (ulong)Nodes[i].Id); h = Numeric.Hash(h, mixture.Lhv); h = Numeric.Hash(h, mixture.AirFuelRatio);
                h = Numeric.Hash(h, mixture.Initial.Fuel); h = Numeric.Hash(h, mixture.Initial.FreshAir);
            }
        for (int i = 0; i < Components.Length; ++i)
        {
            if (ReservoirFractions[i] is { } fractions)
            {
                h = Numeric.Hash(h, (ulong)Components[i].Id); h = Numeric.Hash(h, fractions.Fuel); h = Numeric.Hash(h, fractions.FreshAir);
            }
            if (Burners[i] is { } burner)
            {
                h = Numeric.Hash(h, (ulong)Components[i].Id); var p = burner.Profile;
                h = Numeric.Hash(h, p.CycleAngleRadians); h = Numeric.Hash(h, p.StartAngleRadians); h = Numeric.Hash(h, p.DurationAngleRadians);
                h = Numeric.Hash(h, p.ShapeExponent); h = Numeric.Hash(h, p.BurnCoefficient);
            }
        }
        foreach (var converter in Converters) if (converter is not null) h = converter.Hash(h);
        foreach (var actuator in HydraulicActuators) if (actuator is not null)
        { h = Numeric.Hash(h, (ulong)actuator.Pressure); h = actuator.Hash(h); }
        foreach (var controller in PressureControllers)
        {
            h = Numeric.Hash(h, controller.TargetChannel); h = Numeric.Hash(h, controller.Period);
            h = Numeric.Hash(h, controller.InitialIntegral);
        }
        foreach (var battery in Batteries)
        {
            h = Numeric.Hash(h, unchecked((ulong)battery.Heat));
            var law = battery.Law;
            h = Numeric.Hash(h, law.EmptyOpenCircuitVoltage); h = Numeric.Hash(h, law.FullOpenCircuitVoltage);
            h = Numeric.Hash(h, law.SeriesResistanceOhms); h = Numeric.Hash(h, law.PolarizationResistanceOhms); h = Numeric.Hash(h, law.PolarizationCapacitanceFarads);
        }
        foreach (var piston in Pistons) if (piston is not null)
        {
            h = Numeric.Hash(h, piston.MinimumPositionMeters); h = Numeric.Hash(h, piston.MaximumPositionMeters); h = Numeric.Hash(h, piston.StopStiffnessNewtonsPerMeter);
            h = Numeric.Hash(h, piston.ContactPositionMeters); h = Numeric.Hash(h, piston.ContactStiffnessNewtonsPerMeter);
        }
        foreach (var metering in SpoolValves) if (metering is not null)
        {
            h = Numeric.Hash(h, (ulong)Components[metering.Piston].Id); h = Numeric.Hash(h, metering.Law.ClosedPositionMeters); h = Numeric.Hash(h, metering.Law.FullOpenPositionMeters);
        }
        foreach (var friction in PistonFriction) if (friction is not null)
        {
            h = Numeric.Hash(h, (ulong)Components[friction.Piston].Id); h = Numeric.Hash(h, friction.Radius);
            h = Numeric.Hash(h, friction.StaticFriction); h = Numeric.Hash(h, friction.SlidingFriction); h = Numeric.Hash(h, friction.Surfaces);
        }
        return h;
    }
}
