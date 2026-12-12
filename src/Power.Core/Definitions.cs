// Copyright (C) 2026 Power! contributors
// Licensed under GPL-3.0-or-later with the Unity Linking Exception.
// See COPYING.NOTICE, LICENSE, and UNITY-LINKING-EXCEPTION.md in the repository root.

namespace Power.Core;

public enum Unit
{
    None, KilogramMeterSquared, Radian, RadianPerSecond, NewtonMeter,
    NewtonMeterPerRadian, NewtonMeterSecondPerRadian, Kelvin, JoulePerKelvin,
    WattPerKelvin, Ohm, Henry, NewtonMeterPerAmpere, Ampere, Volt, Joule, Rpm, Degree,
    Meter, Millimeter, CubicMeter, Pascal, Bar, Kilogram, JoulePerKilogramKelvin,
    Liter, SquareMeter, SquareMillimeter, KilogramPerSecond, Watt, Fraction, JoulePerKilogram, StateCode, NewtonMeterSecondSquaredPerRadianSquared, CubicMeterPerPascal, CubicMeterPerSecondPascal, CubicMeterPerSecondSqrtPascal, CubicMeterPerSecond, Newton, CubicMeterPerRadian, VoltPerPascal, VoltPerPascalSecond, Coulomb, Farad, AmpereHour, FractionPerPascal, FractionPerPascalSecond, MeterPerSecond, NewtonPerMeter, NewtonSecondPerMeter, KilogramPerCubicMeter, HenryPerMeter, NewtonSecond,
    PascalSecondPerCubicMeter, PascalSecondSquaredPerCubicMeterSquared, Second
}

public enum Domain { Rotational = 1, Thermal = 2, Gas = 3, Hydraulic = 4, Battery = 5, Translational = 6, Fuel = 7, CompressibleFuel = 8, RelaxingFuel = 9 }
public enum ComponentKind { Shaft = 1, DcMotor, TorqueSource, ThermalLink, SealedCylinder, GasOrifice, GasHeatLink, GasCylinder, PremixedCombustion, Clutch, IdealGear, PlanetaryGear, TorqueConverter, HydraulicResistance, HydraulicOrifice, HydraulicClutch, HydraulicPump, HydraulicRelief, PressureController, BatteryMotor, ResistiveLoad, PressureDutyController, LinearSpring, HydraulicPiston, PistonClutch, ForceSource, HydraulicSpoolValve, GasPiston, GasFuelInjector, FuelFilm, LiquidFuelInjector, Solenoid, TravelStop, NeedleDriver, DualClutchController, DoublePinionPlanetaryGear, CarrierGear, HydraulicAtController, LiquidRailFeed, LiquidFuelTank, LiquidRailReturn, FuelRestriction, FuelHeatLink, FuelChamber, FuelCheckValve, FuelDischarge, FiniteFuelFilm, FuelInertialPipe, EquilibriumFuelDuct, CompressibleFuelChamber, CompressibleFuelNozzle, RelaxingFuelDuct, RelaxingFuelNozzle }
public enum Field
{
    Angle = 1, Speed, Temperature, Current, Twist, Torque,
    Pressure, Volume, Mass, InternalEnergy, PistonDisplacement,
    MassFlow = 12, HeatFlow = 13, Opening = 14,
    SourceWork = 16, HeatRejected, StoredEnergyChange, EnergyResidual,
    ReservoirEnthalpy = 20, MassResidual = 21,
    FuelMass = 22, FreshAirMass, ProductMass, ChemicalEnergy, FuelBurned, HeatReleased,
    FuelEnergyIn, FuelResidual, FreshAirResidual, BurnFrontier, SlipSpeed, ClutchMode, FrictionHeat, TorqueAtB, TorqueAtC, ConstraintError, FluidHeat, SpeedRatio, ConverterDrive, VolumeFlow, HydraulicVolumeIn, HydraulicVolumeResidual, HydraulicWork, ClampForce, StaticCapacity, SlidingCapacity, HydraulicPower, SampledPressure, PressureError, IntegralVoltage, CommandVoltage, StateOfCharge, Charge, TerminalVoltage, PolarizationVoltage, BatteryCurrent, IntegralDuty, CommandDuty, Displacement, LinearSpeed, Force, RequestedFuelDose, DeliveredFuelDose, TotalFuelDelivered, EvaporatedFuelMass, FilmWallHeat, CopperHeat, PredictedFuelMass, PredictionTicks, DriverState, ClosingDelayTicks, RequestedGear, ActualGear, SelectedOddGear, SelectedEvenGear, ShiftPhase, SyncError, ControlFault, LockupState, ActuatorIntegralA, ActuatorIntegralB, ActuatorIntegralC, ActuatorIntegralD, ActuatorIntegralE, ActuatorIntegralF, TankState, FillFraction, CondensedFuelMass, VaporPartialPressure, SaturationPressure, CavitationMargin, VaporMass, VaporMassFraction, VaporVolumeFraction, ElasticEnergy, Entropy, SpecificEnthalpy, TransportEnergy, EntropyProduced, JetKineticEnergy, JetImpulse, ThroatPressure, ExitTemperature, ExitVelocity, Choked, ForwardVolume, ReverseVolume, KineticEnergy, EnergyAtA, EnergyAtB, Density, SoundSpeed, MassAtA, MassAtB, FluxRelativeUncertainty, EquilibriumVaporMassFraction, ChemicalAffinity, VaporMassResidual, VaporMassAtA, VaporMassAtB, TotalVaporDelivered, MeanResidenceTime
}
public enum SimulationStatus { Ok, InvalidTimeStep, InvalidInput, UnknownChannel, NumericalFailure, Busy, Cancelled, ControlledInput }
public enum DiagnosticCode { Schema, Capacity, Id, Unit, Range, Connection, Channel, Solver }

public readonly record struct Quantity(double Value, Unit Unit);
public readonly record struct Scalar(ulong Channel, double Value);
public readonly record struct ScheduledInput(ulong TimeNanoseconds, ulong Channel, double Value);
public readonly record struct ChannelInfo(ulong Id, uint ObjectId, bool IsInput, Unit Unit, string Quantity);
public readonly record struct SnapshotInfo(ulong TimeNanoseconds, ulong StateHash, int ValueCount);
public sealed record ModelDiagnostic(DiagnosticCode Code, uint ObjectId, string Field, string Message);

/// <summary>Composition of one gas volume. Connected volumes must agree until species mixing exists.</summary>
public sealed record GasDefinition
{
    public Quantity GasConstant { get; init; }
    public double Gamma { get; init; }
    /// <summary>Optional fuel/air/products bookkeeping with constant caloric gas properties.</summary>
    public PremixedGasDefinition? Premixed { get; init; }
}

public sealed record MassFractions(double Fuel, double FreshAir);

public sealed record ClutchDefinition
{
    public Quantity StaticCapacity { get; init; }
    public Quantity SlidingCapacity { get; init; }
}

public sealed record PremixedGasDefinition
{
    public Quantity LowerHeatingValue { get; init; }
    public double StoichiometricAirFuelRatio { get; init; }
    public MassFractions? InitialFractions { get; init; }
}

/// <summary>Prescribed forward-crank Wiebe consumption of the available limiting reactant.</summary>
public sealed record WiebeCombustionDefinition
{
    public Quantity CycleAngle { get; init; }
    public Quantity StartAngle { get; init; }
    public Quantity DurationAngle { get; init; }
    public double ShapeExponent { get; init; }
    public double BurnCoefficient { get; init; }
}

public sealed record NodeDefinition(uint Id, Domain Domain, Quantity Storage, Quantity Initial, Quantity Position)
{
    /// <summary>Required for, and only for, <see cref="Domain.Gas"/> nodes.</summary>
    public GasDefinition? Gas { get; init; }
    public BatteryDefinition? Battery { get; init; }
    public EquilibriumFuelDefinition? Fuel { get; init; }
    public Quantity InitialVelocity { get; init; }
    public Quantity InitialVaporMassFraction { get; init; }

    /// <summary>Pure fuel: storage is reference vessel volume, initial is temperature, position is total mass.</summary>
    public static NodeDefinition FuelVolume(uint id, double referenceVolume, double mass, double temperature, EquilibriumFuelDefinition material) =>
        new(id, Domain.Fuel, new(referenceVolume, Unit.CubicMeter), new(temperature, Unit.Kelvin), new(mass, Unit.Kilogram)) { Fuel = material };

    public static NodeDefinition CompressibleFuelVolume(uint id, double volume, double mass, double temperature, EquilibriumFuelDefinition material, double velocity = 0) =>
        new(id, Domain.CompressibleFuel, new(volume, Unit.CubicMeter), new(temperature, Unit.Kelvin), new(mass, Unit.Kilogram)) { Fuel = material, InitialVelocity = new(velocity, Unit.MeterPerSecond) };

    public static NodeDefinition RelaxingFuelVolume(uint id,double volume,double mass,double temperature,EquilibriumFuelDefinition material,double vaporMassFraction,double velocity=0) =>
        new(id,Domain.RelaxingFuel,new(volume,Unit.CubicMeter),new(temperature,Unit.Kelvin),new(mass,Unit.Kilogram)){Fuel=material,InitialVelocity=new(velocity,Unit.MeterPerSecond),InitialVaporMassFraction=new(vaporMassFraction,Unit.Fraction)};
    public static NodeDefinition Rotor(uint id, double inertia, double speed = 0, double angle = 0) =>
        new(id, Domain.Rotational, new(inertia, Unit.KilogramMeterSquared),
            new(speed, Unit.RadianPerSecond), new(angle, Unit.Radian));
    public static NodeDefinition Hydraulic(uint id, double compliance, double gaugePressure = 0) =>
        new(id, Domain.Hydraulic, new(compliance, Unit.CubicMeterPerPascal), new(gaugePressure, Unit.Pascal), default);
    public static NodeDefinition BatteryNode(uint id, double capacityCoulombs, double stateOfCharge,
        BatteryDefinition battery, double polarizationVoltage = 0) =>
        new(id, Domain.Battery, new(capacityCoulombs, Unit.Coulomb), new(stateOfCharge, Unit.Fraction), new(polarizationVoltage, Unit.Volt))
        { Battery = battery };
    public static NodeDefinition Translational(uint id, double massKilograms, double speedMetersPerSecond = 0, double displacementMeters = 0) =>
        new(id, Domain.Translational, new(massKilograms, Unit.Kilogram), new(speedMetersPerSecond, Unit.MeterPerSecond), new(displacementMeters, Unit.Meter));
    public static NodeDefinition Thermal(uint id, double capacity, double temperature) =>
        new(id, Domain.Thermal, new(capacity, Unit.JoulePerKelvin), new(temperature, Unit.Kelvin), default);
    /// <summary>A finite gas volume: storage is the volume, initial is temperature, position is pressure.</summary>
    public static NodeDefinition GasVolume(uint id, double volume, double pressure, double temperature,
        double gasConstant = 287, double gamma = 1.4) =>
        new(id, Domain.Gas, new(volume, Unit.CubicMeter), new(temperature, Unit.Kelvin), new(pressure, Unit.Pascal))
        {
            Gas = new() { GasConstant = new(gasConstant, Unit.JoulePerKilogramKelvin), Gamma = gamma }
        };

    /// <summary>A gas chamber whose volume is supplied by exactly one gas-cylinder component.</summary>
    public static NodeDefinition CylinderGas(uint id, double pressure, double temperature,
        double gasConstant = 287, double gamma = 1.4) =>
        new(id, Domain.Gas, default, new(temperature, Unit.Kelvin), new(pressure, Unit.Pascal))
        { Gas = new() { GasConstant = new(gasConstant, Unit.JoulePerKilogramKelvin), Gamma = gamma } };
}

public sealed record GasCylinderDefinition
{
    public Quantity Bore { get; init; }
    public Quantity Stroke { get; init; }
    public Quantity RodLength { get; init; }
    public Quantity Phase { get; init; }
    public double CompressionRatio { get; init; }
    public Quantity BackPressure { get; init; }
}

/// <summary>Crank-referenced smooth opening envelope for a gas restriction.</summary>
public sealed record ValveTimingDefinition
{
    public uint CrankNode { get; init; }
    public Quantity CycleAngle { get; init; }
    public Quantity OpenAngle { get; init; }
    public Quantity DurationAngle { get; init; }
}

public sealed record SealedCylinderDefinition
{
    public Quantity Bore { get; init; }
    public Quantity Stroke { get; init; }
    public Quantity RodLength { get; init; }
    public Quantity Phase { get; init; }
    public double CompressionRatio { get; init; }
    public Quantity InitialPressure { get; init; }
    public Quantity InitialTemperature { get; init; }
    public Quantity GasConstant { get; init; }
    public double Gamma { get; init; }
    public Quantity BackPressure { get; init; }
}

public sealed record ComponentDefinition
{
    public uint Id { get; init; }
    public ComponentKind Kind { get; init; }
    public uint NodeA { get; init; }
    public uint NodeB { get; init; }
    /// <summary>Carrier node for a planetary gear; zero for every other kind.</summary>
    public uint NodeC { get; init; }
    public uint HeatNode { get; init; }
    public ulong InputChannel { get; init; }
    public Quantity InitialInput { get; init; }
    public Quantity Stiffness { get; init; }
    public Quantity Damping { get; init; }
    public Quantity RestAngle { get; init; }
    public double Ratio { get; init; } = 1;
    public Quantity Resistance { get; init; }
    public Quantity Inductance { get; init; }
    public Quantity Coupling { get; init; }
    public Quantity InitialCurrent { get; init; }
    public Quantity Conductance { get; init; }
    public Quantity AmbientTemperature { get; init; }
    public Quantity Area { get; init; }
    public double DischargeCoefficient { get; init; } = 1;
    public Quantity ReservoirPressure { get; init; }
    public SealedCylinderDefinition? Cylinder { get; init; }
    public GasCylinderDefinition? MovingCylinder { get; init; }
    public GasPistonDefinition? GasPiston { get; init; }
    public GasFuelInjectorDefinition? FuelInjector { get; init; }
    public FuelFilmDefinition? FuelFilm { get; init; }
    public LiquidFuelInjectorDefinition? LiquidFuelInjector { get; init; }
    public SolenoidDefinition? Solenoid { get; init; }
    public TravelStopDefinition? TravelStop { get; init; }
    public NeedleDriverDefinition? NeedleDriver { get; init; }
    public DualClutchControllerDefinition? DualClutchController { get; init; }
    public HydraulicAtControllerDefinition? HydraulicAtController { get; init; }
    public LiquidRailFeedDefinition? LiquidRailFeed { get; init; }
    public LiquidFuelTankDefinition? LiquidFuelTank { get; init; }
    public LiquidRailReturnDefinition? LiquidRailReturn { get; init; }
    public FuelChamberDefinition? FuelChamber { get; init; }
    public CompressibleFuelNozzleDefinition? CompressibleNozzle { get; init; }
    public FuelDischargeDefinition? FuelDischarge { get; init; }
    public FuelInertialPipeDefinition? FuelPipe { get; init; }
    public EquilibriumFuelDuctDefinition? FuelDuct { get; init; }
    /// <summary>Optional gas-orifice timing. InitialInput and its channel then specify peak opening.</summary>
    public ValveTimingDefinition? ValveTiming { get; init; }
    public WiebeCombustionDefinition? Combustion { get; init; }
    public ClutchDefinition? Friction { get; init; }
    public TorqueConverterDefinition? Converter { get; init; }
    public HydraulicRestrictionDefinition? HydraulicRestriction { get; init; }
    public HydraulicClutchDefinition? HydraulicClutch { get; init; }
    public HydraulicPumpDefinition? HydraulicPump { get; init; }
    public PressureControllerDefinition? PressureController { get; init; }
    public PressureDutyControllerDefinition? PressureDutyController { get; init; }
    public HydraulicPistonDefinition? HydraulicPiston { get; init; }
    public PistonClutchDefinition? PistonClutch { get; init; }
    public HydraulicSpoolValveDefinition? SpoolValve { get; init; }
    /// <summary>Required only at a reservoir boundary of a premixed gas network.</summary>
    public MassFractions? ReservoirFractions { get; init; }

    /// <summary>Quasi-steady fluid coupling; a lockup clutch is a separate component.</summary>
    public static ComponentDefinition TorqueConverter(uint id, uint pump, uint turbine, TorqueConverterDefinition maps, uint heat = 0) => new()
    { Id = id, Kind = ComponentKind.TorqueConverter, NodeA = pump, NodeB = turbine, Converter = maps, HeatNode = heat };

    /// <summary>Sample hydraulic pressure on the integer clock and own one DC motor voltage channel.</summary>
    public static ComponentDefinition PressureLoop(uint id, uint pressureNode, ulong setpointChannel,
        double setpointPascals, PressureControllerDefinition controller) => new()
    {
        Id = id, Kind = ComponentKind.PressureController, NodeA = pressureNode, InputChannel = setpointChannel,
        InitialInput = new(setpointPascals, Unit.Pascal), PressureController = controller
    };
    public static ComponentDefinition PressureDutyLoop(uint id, uint pressureNode, ulong setpointChannel,
        double setpointPascals, PressureDutyControllerDefinition controller) => new()
    {
        Id = id, Kind = ComponentKind.PressureDutyController, NodeA = pressureNode, InputChannel = setpointChannel,
        InitialInput = new(setpointPascals, Unit.Pascal), PressureDutyController = controller
    };
    /// <summary>Ideal averaged bidirectional duty transformer feeding an RL motor from one battery bus.</summary>
    public static ComponentDefinition BatteryMotor(uint id, uint shaft, uint battery, uint heat, ulong channel,
        double resistance, double inductance, double coupling, double duty, double current = 0) => new()
    {
        Id = id, Kind = ComponentKind.BatteryMotor, NodeA = shaft, NodeB = battery, HeatNode = heat, InputChannel = channel,
        Resistance = new(resistance, Unit.Ohm), Inductance = new(inductance, Unit.Henry), Coupling = new(coupling, Unit.NewtonMeterPerAmpere),
        InitialCurrent = new(current, Unit.Ampere), InitialInput = new(duty, Unit.Fraction)
    };
    public static ComponentDefinition ResistiveLoad(uint id, uint battery, double resistance,
        uint heat = 0, ulong channel = 0, double opening = 1) => new()
    {
        Id = id, Kind = ComponentKind.ResistiveLoad, NodeA = battery, HeatNode = heat, InputChannel = channel,
        Resistance = new(resistance, Unit.Ohm), InitialInput = new(opening, Unit.Fraction)
    };
    public static ComponentDefinition LiquidFilm(uint id,uint receiver,uint wall,double conductance,FuelFilmDefinition film)=>new()
    {Id=id,Kind=ComponentKind.FuelFilm,NodeA=receiver,NodeB=wall,Conductance=new(conductance,Unit.WattPerKelvin),FuelFilm=film};
    public static ComponentDefinition SolenoidCoil(uint id, uint slider, uint heat, ulong voltageChannel,
        double resistance, double inductance, double gradient, double reference = 0, double voltage = 0, double current = 0) => new()
    {
        Id = id, Kind = ComponentKind.Solenoid, NodeA = slider, HeatNode = heat, InputChannel = voltageChannel,
        Resistance = new(resistance, Unit.Ohm), Inductance = new(inductance, Unit.Henry), InitialCurrent = new(current, Unit.Ampere),
        InitialInput = new(voltage, Unit.Volt), Solenoid = new() { ReferencePosition = new(reference, Unit.Meter), InductanceGradient = new(gradient, Unit.HenryPerMeter) }
    };
    public static ComponentDefinition StrokeStop(uint id, uint slider, double minimum, double maximum, double stiffness) => new()
    { Id = id, Kind = ComponentKind.TravelStop, NodeA = slider, TravelStop = new() { MinimumPosition = new(minimum, Unit.Meter), MaximumPosition = new(maximum, Unit.Meter), Stiffness = new(stiffness, Unit.NewtonPerMeter) } };
    public static ComponentDefinition NeedleDrive(uint id, uint crank, NeedleDriverDefinition driver) => new()
    { Id = id, Kind = ComponentKind.NeedleDriver, NodeA = crank, NeedleDriver = driver };
    public static ComponentDefinition AtControl(uint id, uint input, ulong requestChannel, int requestedRange, HydraulicAtControllerDefinition controller) => new()
    { Id = id, Kind = ComponentKind.HydraulicAtController, NodeA = input, InputChannel = requestChannel, InitialInput = new(requestedRange, Unit.StateCode), HydraulicAtController = controller };
    public static ComponentDefinition DctControl(uint id, uint engine, ulong requestedGearChannel, int requestedGear, DualClutchControllerDefinition controller) => new()
    { Id = id, Kind = ComponentKind.DualClutchController, NodeA = engine, InputChannel = requestedGearChannel, InitialInput = new(requestedGear, Unit.StateCode), DualClutchController = controller };
    public static ComponentDefinition RailReturn(uint id, uint receiver, LiquidRailReturnDefinition route) => new()
    { Id=id,Kind=ComponentKind.LiquidRailReturn,NodeA=receiver,LiquidRailReturn=route };
    public static ComponentDefinition FuelTank(uint id, uint receiver, LiquidFuelTankDefinition tank) => new()
    { Id=id, Kind=ComponentKind.LiquidFuelTank, NodeA=receiver, LiquidFuelTank=tank };
    public static ComponentDefinition RailFeed(uint id, uint receiver, LiquidRailFeedDefinition feed) => new()
    { Id=id,Kind=ComponentKind.LiquidRailFeed,NodeA=receiver,LiquidRailFeed=feed };
    public static ComponentDefinition LiquidFuelMeter(uint id, uint receiver, double area, double coefficient,
        ulong doseChannel, double doseKilograms, LiquidFuelInjectorDefinition injector) => new()
    {
        Id = id, Kind = ComponentKind.LiquidFuelInjector, NodeA = receiver, Area = new(area, Unit.SquareMeter),
        DischargeCoefficient = coefficient, InputChannel = doseChannel, InitialInput = new(doseKilograms, Unit.Kilogram),
        LiquidFuelInjector = injector
    };
    public static ComponentDefinition FuelMeter(uint id, uint source, uint receiver, double area, double coefficient, ulong doseChannel, double doseKilograms, GasFuelInjectorDefinition timing) => new()
    { Id = id, Kind = ComponentKind.GasFuelInjector, NodeA = source, NodeB = receiver, Area = new(area, Unit.SquareMeter), DischargeCoefficient = coefficient, InputChannel = doseChannel, InitialInput = new(doseKilograms, Unit.Kilogram), FuelInjector = timing };
    public static ComponentDefinition GasActuator(uint id, uint slider, uint gas, GasPistonDefinition geometry) => new()
    { Id = id, Kind = ComponentKind.GasPiston, NodeA = slider, NodeB = gas, GasPiston = geometry };
    public static ComponentDefinition Piston(uint id, uint slider, uint chamber, HydraulicPistonDefinition piston) => new()
    { Id = id, Kind = ComponentKind.HydraulicPiston, NodeA = slider, NodeB = chamber, HydraulicPiston = piston };
    public static ComponentDefinition ContactClutch(uint id, uint a, uint b, PistonClutchDefinition clutch, uint heat = 0, double ratio = 1) => new()
    { Id = id, Kind = ComponentKind.PistonClutch, NodeA = a, NodeB = b, PistonClutch = clutch, HeatNode = heat, Ratio = ratio };
    public static ComponentDefinition Force(uint id, uint slider, ulong channel, double forceNewtons) => new()
    { Id = id, Kind = ComponentKind.ForceSource, NodeA = slider, InputChannel = channel, InitialInput = new(forceNewtons, Unit.Newton) };
    public static ComponentDefinition LinearSpring(uint id, uint a, uint b, double stiffness, double damping, double rest = 0, uint heat = 0, double ratio = 1) => new()
    {
        Id = id, Kind = ComponentKind.LinearSpring, NodeA = a, NodeB = b, HeatNode = heat,
        Stiffness = new(stiffness, Unit.NewtonPerMeter), Damping = new(damping, Unit.NewtonSecondPerMeter), RestAngle = new(rest, Unit.Meter), Ratio = ratio
    };

    /// <summary>Permanent lossless speed constraint omega_A = ratio * omega_B.</summary>
    public static ComponentDefinition IdealGear(uint id, uint a, uint b, double ratio) => new()
    { Id = id, Kind = ComponentKind.IdealGear, NodeA = a, NodeB = b, Ratio = ratio };

    /// <summary>Carrier-relative constraint: A - ratio * B + (ratio - 1) * carrier = 0.</summary>
    public static ComponentDefinition CarrierGear(uint id, uint a, uint b, uint carrier, double ratio) => new()
    { Id = id, Kind = ComponentKind.CarrierGear, NodeA = a, NodeB = b, NodeC = carrier, Ratio = ratio };

    /// <summary>Double-pinion constraint: sun - ratio * ring + (ratio - 1) * carrier = 0.</summary>
    public static ComponentDefinition DoublePinionPlanetary(uint id, uint sun, uint ring, uint carrier, double ringToSunTeethRatio) => new()
    { Id = id, Kind = ComponentKind.DoublePinionPlanetaryGear, NodeA = sun, NodeB = ring, NodeC = carrier, Ratio = ringToSunTeethRatio };
    /// <summary>Permanent Willis constraint: sun + ratio * ring = (1 + ratio) * carrier.</summary>
    public static ComponentDefinition PlanetaryGear(uint id, uint sun, uint ring, uint carrier, double ringToSunTeethRatio) => new()
    { Id = id, Kind = ComponentKind.PlanetaryGear, NodeA = sun, NodeB = ring, NodeC = carrier, Ratio = ringToSunTeethRatio };

    /// <summary>Controlled linear hydraulic conductance with an explicit pressure reservoir when B is zero.</summary>
    public static ComponentDefinition HydraulicResistance(uint id, uint a, uint b, double conductance, double reservoirPressure = 0,
        ulong channel = 0, double opening = 1, uint heat = 0) => new()
    {
        Id = id, Kind = ComponentKind.HydraulicResistance, NodeA = a, NodeB = b, HeatNode = heat,
        InputChannel = channel, InitialInput = new(opening, Unit.Fraction), ReservoirPressure = b == 0 ? new(reservoirPressure, Unit.Pascal) : default,
        HydraulicRestriction = new() { Coefficient = new(conductance, Unit.CubicMeterPerSecondPascal) }
    };
    public static ComponentDefinition Spool(uint id, uint a, uint b, double coefficient, double transitionPressure,
        HydraulicSpoolValveDefinition land, double reservoirPressure = 0, uint heat = 0) => new()
    {
        Id = id, Kind = ComponentKind.HydraulicSpoolValve, NodeA = a, NodeB = b, HeatNode = heat, SpoolValve = land,
        HydraulicRestriction = new() { Coefficient = new(coefficient, Unit.CubicMeterPerSecondSqrtPascal), TransitionPressure = new(transitionPressure, Unit.Pascal) },
        ReservoirPressure = b == 0 ? new(reservoirPressure, Unit.Pascal) : default
    };
    public static ComponentDefinition HydraulicOrifice(uint id, uint a, uint b, double coefficient, double transitionPressure,
        double reservoirPressure = 0, ulong channel = 0, double opening = 1, uint heat = 0) => new()
    {
        Id = id, Kind = ComponentKind.HydraulicOrifice, NodeA = a, NodeB = b, HeatNode = heat,
        InputChannel = channel, InitialInput = new(opening, Unit.Fraction), ReservoirPressure = b == 0 ? new(reservoirPressure, Unit.Pascal) : default,
        HydraulicRestriction = new() { Coefficient = new(coefficient, Unit.CubicMeterPerSecondSqrtPascal), TransitionPressure = new(transitionPressure, Unit.Pascal) }
    };
    /// <summary>Ideal reversible pump: A is the shaft, B is the outlet; zero inlet selects the explicit reservoir.</summary>
    public static ComponentDefinition DisplacementPump(uint id, uint shaft, uint outlet, double displacement,
        uint inlet = 0, double reservoirPressure = 0) => new()
    {
        Id = id, Kind = ComponentKind.HydraulicPump, NodeA = shaft, NodeB = outlet,
        HydraulicPump = new() { InletNode = inlet, Displacement = new(displacement, Unit.CubicMeterPerRadian) },
        ReservoirPressure = inlet == 0 ? new(reservoirPressure, Unit.Pascal) : default
    };
    /// <summary>One-way relief: Q = conductance * max(p_A - p_B - crackingPressure, 0).</summary>
    public static ComponentDefinition PressureRelief(uint id, uint a, uint b, double conductance, double crackingPressure,
        double reservoirPressure = 0, uint heat = 0) => new()
    {
        Id = id, Kind = ComponentKind.HydraulicRelief, NodeA = a, NodeB = b, HeatNode = heat,
        ReservoirPressure = b == 0 ? new(reservoirPressure, Unit.Pascal) : default,
        HydraulicRestriction = new() { Coefficient = new(conductance, Unit.CubicMeterPerSecondPascal), CrackingPressure = new(crackingPressure, Unit.Pascal) }
    };
    public static ComponentDefinition PressureClutch(uint id, uint a, uint b, HydraulicClutchDefinition actuator, double ratio = 1, uint heat = 0) => new()
    { Id = id, Kind = ComponentKind.HydraulicClutch, NodeA = a, NodeB = b, HydraulicClutch = actuator, Ratio = ratio, HeatNode = heat };

    public static ComponentDefinition Clutch(uint id, uint a, uint b, double staticCapacity,
        double slidingCapacity, ulong channel = 0, double engagement = 1, double ratio = 1, uint heat = 0) => new()
    {
        Id = id, Kind = ComponentKind.Clutch, NodeA = a, NodeB = b, HeatNode = heat,
        InputChannel = channel, InitialInput = new(engagement, Unit.Fraction), Ratio = ratio,
        Friction = new() { StaticCapacity = new(staticCapacity, Unit.NewtonMeter), SlidingCapacity = new(slidingCapacity, Unit.NewtonMeter) }
    };

    public static ComponentDefinition PremixedCombustion(uint id, uint crank, uint gas,
        WiebeCombustionDefinition combustion, ulong channel = 0, double multiplier = 1) => new()
    {
        Id = id, Kind = ComponentKind.PremixedCombustion, NodeA = crank, NodeB = gas,
        Combustion = combustion, InputChannel = channel, InitialInput = new(multiplier, Unit.Fraction)
    };

    public static ComponentDefinition SealedCylinder(uint id, uint crank, SealedCylinderDefinition cylinder) => new()
    {
        Id = id, Kind = ComponentKind.SealedCylinder, NodeA = crank, Cylinder = cylinder
    };

    /// <summary>Couple a crank to a gas chamber with independently evolving mass and energy.</summary>
    public static ComponentDefinition GasCylinder(uint id, uint crank, uint gas, GasCylinderDefinition geometry) => new()
    { Id = id, Kind = ComponentKind.GasCylinder, NodeA = crank, NodeB = gas, MovingCylinder = geometry };

    public static ComponentDefinition Shaft(uint id, uint a, uint b, double stiffness,
        double damping, double ratio = 1, uint heat = 0, double rest = 0) => new()
    {
        Id = id, Kind = ComponentKind.Shaft, NodeA = a, NodeB = b, HeatNode = heat,
        Stiffness = new(stiffness, Unit.NewtonMeterPerRadian),
        Damping = new(damping, Unit.NewtonMeterSecondPerRadian),
        RestAngle = new(rest, Unit.Radian), Ratio = ratio
    };
    public static ComponentDefinition Motor(uint id, uint a, uint heat, ulong channel,
        double resistance, double inductance, double coupling, double voltage, double current = 0) => new()
    {
        Id = id, Kind = ComponentKind.DcMotor, NodeA = a, HeatNode = heat, InputChannel = channel,
        Resistance = new(resistance, Unit.Ohm), Inductance = new(inductance, Unit.Henry),
        Coupling = new(coupling, Unit.NewtonMeterPerAmpere), InitialCurrent = new(current, Unit.Ampere),
        InitialInput = new(voltage, Unit.Volt)
    };
    public static ComponentDefinition Torque(uint id, uint a, ulong channel, double torque) => new()
    {
        Id = id, Kind = ComponentKind.TorqueSource, NodeA = a, InputChannel = channel,
        InitialInput = new(torque, Unit.NewtonMeter)
    };
    public static ComponentDefinition ThermalLink(uint id, uint a, uint b, double conductance,
        double ambient = 0) => new()
    {
        Id = id, Kind = ComponentKind.ThermalLink, NodeA = a, NodeB = b,
        Conductance = new(conductance, Unit.WattPerKelvin),
        AmbientTemperature = b == 0 ? new(ambient, Unit.Kelvin) : default
    };
    /// <summary>A restriction between two finite gas volumes. Opening is a fraction in [0, 1].</summary>
    public static ComponentDefinition GasOrifice(uint id, uint a, uint b, double area,
        double dischargeCoefficient = 1, ulong channel = 0, double opening = 1) => new()
    {
        Id = id, Kind = ComponentKind.GasOrifice, NodeA = a, NodeB = b, InputChannel = channel,
        Area = new(area, Unit.SquareMeter), DischargeCoefficient = dischargeCoefficient,
        InitialInput = new(opening, Unit.Fraction)
    };
    /// <summary>A restriction between one finite gas volume and a fixed pressure/temperature reservoir.</summary>
    public static ComponentDefinition GasReservoir(uint id, uint a, double area, double pressure,
        double temperature, double dischargeCoefficient = 1, ulong channel = 0, double opening = 1) => new()
    {
        Id = id, Kind = ComponentKind.GasOrifice, NodeA = a, InputChannel = channel,
        Area = new(area, Unit.SquareMeter), DischargeCoefficient = dischargeCoefficient,
        ReservoirPressure = new(pressure, Unit.Pascal), AmbientTemperature = new(temperature, Unit.Kelvin),
        InitialInput = new(opening, Unit.Fraction)
    };
    public static ComponentDefinition FiniteLiquidFilm(uint id, uint gas, uint wall, double conductance, FuelFilmDefinition definition) =>
        LiquidFilm(id, gas, wall, conductance, definition) with { Kind = ComponentKind.FiniteFuelFilm };
    public static ComponentDefinition FuelDischargeNozzle(uint id, uint source, uint receiver, FuelDischargeDefinition definition,
        double areaSquareMeters, double dischargeCoefficient, ulong channel = 0, double opening = 1) => new()
    {
        Id = id, Kind = ComponentKind.FuelDischarge, NodeA = source, NodeB = receiver, FuelDischarge = definition,
        Area = new(areaSquareMeters, Unit.SquareMeter), DischargeCoefficient = dischargeCoefficient, InputChannel = channel, InitialInput = new(opening, Unit.Fraction)
    };
    public static ComponentDefinition RelaxingNozzle(uint id, uint a, uint b, uint wall, EquilibriumFuelDuctDefinition definition) =>
        new() { Id = id, Kind = ComponentKind.RelaxingFuelNozzle, NodeA = a, NodeB = b, HeatNode = wall, FuelDuct = definition };

    public static ComponentDefinition RelaxingDuct(uint id,uint a,uint b,uint wall,EquilibriumFuelDuctDefinition definition) =>
        new(){Id=id,Kind=ComponentKind.RelaxingFuelDuct,NodeA=a,NodeB=b,HeatNode=wall,FuelDuct=definition};
    public static ComponentDefinition CompressibleNozzleValve(uint id, uint a, uint b, uint wall, CompressibleFuelNozzleDefinition definition, ulong input = 0, double opening = 1) => new()
    { Id=id,Kind=ComponentKind.CompressibleFuelNozzle,NodeA=a,NodeB=b,HeatNode=wall,CompressibleNozzle=definition,InputChannel=input,InitialInput=new(opening,Unit.Fraction) };
    public static ComponentDefinition CompressibleChamber(uint id, uint shaft, uint fuel, FuelChamberDefinition geometry) => new()
    { Id = id, Kind = ComponentKind.CompressibleFuelChamber, NodeA = shaft, NodeB = fuel, FuelChamber = geometry };
    public static ComponentDefinition FuelChamberPump(uint id, uint shaft, uint fuel, FuelChamberDefinition geometry) => new()
    { Id = id, Kind = ComponentKind.FuelChamber, NodeA = shaft, NodeB = fuel, FuelChamber = geometry };
    public static ComponentDefinition EquilibriumDuct(uint id, uint a, uint b, uint wall, EquilibriumFuelDuctDefinition definition) => new()
    { Id = id, Kind = ComponentKind.EquilibriumFuelDuct, NodeA = a, NodeB = b, HeatNode = wall, FuelDuct = definition };
    public static ComponentDefinition InertialFuelPipe(uint id, uint a, uint b, uint wall, FuelInertialPipeDefinition definition) => new()
    { Id = id, Kind = ComponentKind.FuelInertialPipe, NodeA = a, NodeB = b, HeatNode = wall, FuelPipe = definition };
    public static ComponentDefinition FuelCheckValve(uint id, uint a, uint b, double conductance, ulong channel = 0, double opening = 1) =>
        FuelRestriction(id, a, b, conductance, channel, opening) with { Kind = ComponentKind.FuelCheckValve };
    public static ComponentDefinition FuelRestriction(uint id, uint a, uint b, double conductance, ulong channel = 0, double opening = 1) => new()
    {
        Id = id, Kind = ComponentKind.FuelRestriction, NodeA = a, NodeB = b,
        Conductance = new(conductance, Unit.CubicMeterPerSecondPascal), InputChannel = channel, InitialInput = new(opening, Unit.Fraction)
    };
    public static ComponentDefinition FuelHeatLink(uint id, uint fuel, uint wall, double conductance) => new()
    { Id = id, Kind = ComponentKind.FuelHeatLink, NodeA = fuel, NodeB = wall, Conductance = new(conductance, Unit.WattPerKelvin) };

    /// <summary>Conductive heat exchange between a finite gas volume and a thermal node.</summary>
    public static ComponentDefinition GasHeatLink(uint id, uint gas, uint wall, double conductance) => new()
    {
        Id = id, Kind = ComponentKind.GasHeatLink, NodeA = gas, NodeB = wall,
        Conductance = new(conductance, Unit.WattPerKelvin)
    };
}

public sealed record ModelDefinition
{
    public int SchemaVersion { get; init; } = 1;
    public ulong StepNanoseconds { get; init; } = 100_000;
    public NodeDefinition[] Nodes { get; init; } = [];
    public ComponentDefinition[] Components { get; init; } = [];
}

public sealed class ModelCompileException(DiagnosticCode code, uint objectId, string field, string message)
    : ArgumentException($"Object {objectId}, {field}: {message}")
{
    public DiagnosticCode Code { get; } = code;
    public uint ObjectId { get; } = objectId;
    public string Field { get; } = field;
}

public static class Channels
{
    public static ulong Output(uint objectId, Field field) => 0x8000000000000000UL | ((ulong)objectId << 8) | (uint)field;
}
