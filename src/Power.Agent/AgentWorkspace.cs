// Copyright (C) 2026 Power! contributors
// Licensed under GPL-3.0-or-later with the Unity Linking Exception.
// See COPYING.NOTICE, LICENSE, and UNITY-LINKING-EXCEPTION.md in the repository root.

using System.Globalization;
using System.Text.Json;
using Power.Core;
using Power.Experiments;
using Power.Assets;
using System.Security.Cryptography;

namespace Power.Agent;

/// <summary>Transport-independent, process-local agent workspace. No Unity, credentials, network, or file access.</summary>
public sealed class AgentWorkspace
{
    public const int MaxSessions = 16;
    private sealed class Session(Simulation simulation)
    {
        internal readonly Simulation Simulation = simulation;
        internal readonly Scalar[] Buffer = new Scalar[simulation.Model.OutputCount];
        internal ulong Revision;
    }
    private readonly object _gate = new();
    private readonly Dictionary<string, Session> _sessions = new(StringComparer.Ordinal);

    public static AgentReply Capabilities() => AgentReply.Success(new
    {
        version = "0.47.0", model_schema = "power.model.v1", report_schema = "power.experiment_report.v2", asset_format = AssetCodec.FormatName,
        readable_asset_formats = Enumerable.Range(1, AssetCodec.FormatVersion).Select(version => $"power.asset.v{version}").ToArray(),
        domains = new[] { "rotational", "thermal", "gas", "hydraulic", "battery", "translational", "fuel", "compressible_fuel", "relaxing_fuel" },
        components = new[] { "shaft", "dc_motor", "torque_source", "thermal_link", "sealed_cylinder", "gas_orifice", "gas_heat_link", "gas_cylinder", "premixed_combustion", "clutch", "ideal_gear", "planetary_gear", "torque_converter", "hydraulic_resistance", "hydraulic_orifice", "hydraulic_clutch", "hydraulic_pump", "hydraulic_relief", "pressure_controller", "battery_motor", "resistive_load", "pressure_duty_controller", "linear_spring", "hydraulic_piston", "piston_clutch", "force_source", "hydraulic_spool_valve", "gas_piston", "gas_fuel_injector", "fuel_film", "liquid_fuel_injector", "solenoid", "travel_stop", "needle_driver", "dct_controller", "double_pinion_planetary_gear", "carrier_gear", "at_controller", "liquid_rail_feed", "liquid_fuel_tank", "liquid_rail_return", "fuel_restriction", "fuel_heat_link", "fuel_chamber", "fuel_check_valve", "finite_fuel_film", "fuel_discharge", "fuel_inertial_pipe", "equilibrium_fuel_duct", "compressible_fuel_chamber", "compressible_fuel_nozzle", "relaxing_fuel_duct", "relaxing_fuel_nozzle" },
        examples = LaboratoryCatalog.Entries.Where(lab => lab.AgentExample).Select(lab => lab.Name).ToArray(),
        limits = new { nodes = CompiledModel.MaxNodes, components = CompiledModel.MaxComponents, states = CompiledModel.MaxStates,
            sessions = MaxSessions, ticks_per_step = 1_000_000, experiment_ticks = 10_000_000, document_bytes = 1_048_576, asset_bytes = AssetCodec.MaxBytes },
        determinism = "Exact replay within the same binary/runtime/architecture. Compare tolerances across platforms.",
        fidelity = new[] { "linear_lumped", "sealed_adiabatic_gas", "finite_volume_gas_exchange", "moving_cylinder_gas_exchange", "crank_timed_gas_exchange", "premixed_gas_transport", "premixed_wiebe_combustion", "hybrid_clutch_powertrain", "constrained_gear_powertrain", "quasisteady_converter_powertrain", "compliant_hydraulic_powertrain", "shaft_driven_hydraulics", "sampled_pressure_control", "battery_electromechanical", "battery_pressure_control", "dynamic_piston_powertrain", "mechanically_regulated_hydraulics", "linear_gas_actuation", "gas_accumulator_powertrain", "cycle_fuel_metering", "metered_fired_powertrain", "finite_liquid_film_evaporation", "film_evaporation_fired_powertrain", "finite_liquid_fuel_delivery", "liquid_injected_fired_powertrain", "electromagnetic_linear_actuation", "elastic_translational_contact", "needle_actuated_liquid_delivery", "needle_actuated_fired_powertrain", "closure_compensated_liquid_delivery", "closure_compensated_fired_powertrain", "sampled_dual_clutch_control", "sampled_hydraulic_at_control", "pump_fed_liquid_fuel_powertrain", "finite_tank_liquid_fuel_powertrain", "recirculating_liquid_fuel_powertrain", "geometric_tank_liquid_fuel_powertrain", "equilibrium_liquid_fuel_powertrain", "equilibrium_tank_liquid_fuel_powertrain", "homogeneous_equilibrium_fuel_network", "shaft_driven_equilibrium_fuel_pump", "finite_volume_equilibrium_fuel_receiver", "finite_volume_fuel_discharge_powertrain", "liquid_inertial_fuel_network", "equilibrium_compressible_fuel_transport", "compressible_fuel_equilibrium", "shaft_driven_compressible_fuel", "frozen_compressible_fuel_nozzle_network", "equilibrium_compressible_fuel_nozzle_network", "homogeneous_relaxing_fuel_transport", "homogeneous_relaxing_fuel_boundaries", "resolved_relaxing_fuel_nozzle" }, calibration = "unverified",
        relaxing_fuel_nozzle = new
        {
            domain = "relaxing_fuel", component = "relaxing_fuel_nozzle", example = "relaxing-fuel-nozzle",
            geometry = new { cells_min = 1, cells_max = 24, face_areas = "cells.length + 1", units = new[] { "m2", "mm2" },
                order = "From node_a to node_b, including both end faces. Cell length is volume divided by mean face area." },
            transport = "Bidirectional fixed passage with finite mixed reservoirs. Cell pressure acts on the area change. Solid walls absorb impulse and the declared share of friction heat. Use separate frozen metering for a moving needle.",
            residence = new { field = "mean_residence_time", unit = "s", scope = "Internal cells only. Mass-weighted time since entry or initialization. Inflow at either end resets age to zero." },
            limits = "Homogeneous first-order finite volumes. Numerical diffusion affects transit. No spray, slip, moving throat, critical-flow guarantee or calibrated phase time.",
            recovery = "Supply distinct relaxing_fuel cells, one more face area than cells and no scalar area. Reduce step_ns for short cells and check material bounds."
        },
        relaxing_fuel = new
        {
            domain="relaxing_fuel",component="relaxing_fuel_duct",
            boundaries="compressible_fuel_chamber accepts a relaxing_fuel node with fixed-quality reversible work. compressible_fuel_nozzle connects two relaxing_fuel reservoirs only with phase_mode frozen, preserving vapor mass and transferred stagnation enthalpy. Mixed equilibrium/relaxing ports and equilibrium transit are rejected.",
            coupling="One global source per node around CFL-bounded duct and inventory-bounded nozzle intervals. Mechanical volume work preserves quality and entropy; chemical relaxation is separate. Shared reservoirs are not relaxed per connection. First-order transport and finite-step splitting still require refinement.",
            vapor_metering="total_vapor_delivered is cumulative frozen vapor mass through each relaxing nozzle. It closes port inventories alongside phase source histories.",
            state="Node volume (rigid unless a compressible_fuel_chamber owns its geometry), total mass, temperature, initial_velocity and explicit initial_vapor_mass_fraction. Matching compressible caloric material plus phase_relaxation_time_ns from 1 through 3600000000000; each node owns its own relaxation time.",
            closure="Common phase pressure/temperature/velocity at fixed vapor quality; compressible zero-thermal-expansion liquid cold energy and ideal vapor. Quality is an independent state, not an equilibrium projection. Sound speed is frozen at fixed quality.",
            source="At fixed density and internal energy, x_dot=(x_equilibrium-x)/tau. The isolated exponential update is exact for constant tau and conserves mass, momentum and total energy. Chemical affinity is liquid minus vapor chemical potential; entropy gradient at fixed u,v is affinity/T. Each accepted source checks direction and entropy.",
            transport="Conservative Rusanov mass/momentum/total-energy/vapor-mass transport; finite stationary mixed reservoirs and 1..24 rigid internal cells. Each internal cell has one duct owner. Same explicit area, resistance and finite-wall friction routing as equilibrium ducts.",
            numerics="Global CFL substeps apply one half-source to every relaxing node, conservative transport, then one half-source. Relaxing boundary models include frozen nozzle substeps bounded by 0.02 times the smaller port inventory and split around volume work. Shared reservoirs receive source time once. First-order transport remains first order. At most 4096 global substeps per interval; rollback includes every phase state, compensated port history and input.",
            observables="Actual and equilibrium vapor quality, vapor mass, frozen sound speed, chemical_affinity, net-tick evaporated/condensed histories, relaxation entropy and mean net phase transfer; vapor_mass_at_a/b on relaxing ducts and global vapor_mass_residual.",
            limits="Positive pressure, declared temperature/pressure and representability bounds. No negative liquid tension, phase slip, nucleation-barrier law, carrier gas or fired receiver. Moving mixed reservoirs and frozen nozzle boundaries are supported; duct cells remain rigid. Constant tau is an unverified research input, not the published empirical HRM correlation or measured material evidence.",
            recovery="On numerical_failure reduce step_ns and inspect material bounds, phase quality, density and stiffness. A successful call is separate from physical accuracy, KPIs, calibration or Unity acceptance."
        },
        compressible_fuel_nozzle = new
        {
            component = "compressible_fuel_nozzle", domain = "compressible_fuel", domains = new[] { "compressible_fuel", "relaxing_fuel" }, phase_modes = new[] { "frozen", "equilibrium" }, phase_mode = "frozen",
            ports = "One-way A-to-B pressure-driven flow between compatible mixed reservoirs; internal duct cells are excluded. A finite thermal heat_node is required.",
            material = "Compressible zero-thermal-expansion liquid cold energy and ideal vapor share the bulk EOS. compressible_fuel reservoirs use instantaneous equilibrium and frozen or equilibrium transit. relaxing_fuel reservoirs evolve independent vapor mass with their own finite relaxation times and permit only frozen transit; mixed-domain ports are rejected.",
            choking = "Unique maximum of frozen isentropic mass flux; includes compressible liquid and ideal-vapor limits. Frozen acoustic speed differs from equilibrium acoustic speed.",
            controls = "Explicit fraction initial_input and optional input_channel; optional needle_node, closed_position and full_open_position multiply opening by actual translational position. No automatic dose quota or axial hydraulic needle force.",
            accounting = "Donor loses stagnation enthalpy; explicit wall_kinetic_fraction routes ideal jet kinetic energy to the finite stationary wall, remainder thermalizes in the receiver. Stationary jet impulse adds no mechanical work.",
            numerics = "First-order adaptive conservative substeps, at most 4096 per interval and 64 halvings per candidate. Check both reservoir states and total pair entropy; whole-batch rollback on failure. Pressure closure allows 128*binary64_epsilon*max(K,pA,pB) rounding without clamping outputs.",
            equilibrium = new
            {
                material = "Pressure-specific-entropy inversion of the same chemical-equilibrium EOS; vapor quality changes during transit. Inclusive temperature endpoints allow binary64 rounding only.",
                maximum_flux = "Global branch-and-bound over the complete receiver-to-source pressure interval. Positive isentropic compressibility gives increasing density and decreasing enthalpy drop with pressure; interval upper bounds are rho(high)*sqrt(2*drop_upper(low)). No unique smooth maximum is assumed.",
                accuracy = "Each local constitutive rate is a lower bound on the model maximum, with flux_relative_uncertainty at most 1e-4. Endpoint enthalpy error enclosures are intersected with monotone pressure-integral bounds; small-drop cases refine Riemann sums. The last-accepted numerical flux enclosure does not bound first-order time integration, delivered mass or calibration uncertainty.",
                limits = "512 stack intervals, 8192 splits, up to 256 pressure-integration panels and 80 closure iterations; no shared mutable solver workspace. Failure to resolve the declared envelope rejects the batch.",
                choking = "Interior smooth critical states satisfy velocity=sound speed. A phase-boundary maximum can be nonsmooth; choked marks the selected throat above receiver pressure within numerical flux uncertainty. It does not imply sonic equality at a phase kink.",
                output = "last-accepted flux_relative_uncertainty on equilibrium nozzle components; frozen components retain their previous channels and hashes"
            },
            recovery = "Reduce step_ns after numerical_failure and inspect source depletion, material temperature/pressure bounds, needle travel, valve areas and nozzle closure resolution. Choking, calibration and successful execution remain distinct.",
            remaining = "Finite-rate nozzle transit, resolved spray and fired receiver coupling, measured valve maps and actual Unity acceptance"
        },
        compressible_fuel_chamber = new
        {
            domain = "compressible_fuel", domains = new[] { "compressible_fuel", "relaxing_fuel" }, component = "compressible_fuel_chamber",
            ports = "node_a is a rotational shaft; node_b is a mixed compressible reservoir with one geometry owner, zero bulk velocity and no internal duct-cell ownership",
            geometry = "minimum_reference_volume and swept_volume in m3 or l; phase in rad or deg; actual rigid volume is minimum+swept*sin((angle-phase)/2)^2; initial storage must match",
            work = "Closed reversible fixed-mass entropy inversion; fluid cold compression and caloric energy pay -integral(p dV); the same discrete energy change drives shaft torque. Relaxing-domain work holds vapor quality fixed and separates chemical relaxation from mechanical trials.",
            coupling = "joint gear-projected mechanical solve with converter, hydraulic and clutch trials; half duct flow / full mechanical work / half duct flow; full transport remains first order",
            outputs = new[] { "volume", "torque", "hydraulic_power", "hydraulic_work" },
            limits = "zero external case pressure, massless geometry, mixed chamber with no resolved bulk kinetic energy, no check valve or direct opening input; ideal vapor and zero-thermal-expansion liquid",
            recovery = "reduce step_ns after numerical_failure; inspect material temperature/pressure bounds, chamber volume and shaft angular increment; the whole batch rolls back",
            remaining = "finite-rate internal nozzle residence and fired receiver coupling, phase slip, measured material relaxation and actual Unity acceptance"
        },
        equilibrium_fuel_duct = new
        {
            domain = "compressible_fuel", component = "equilibrium_fuel_duct",
            material = "Explicit liquid_bulk_modulus in Pa replaces vessel compliance. Node storage declares initial volume, with optional compressible_fuel_chamber geometry; total mass, temperature and initial_velocity in m_s are explicit. Matching material and LHV across reservoirs and cells.",
            thermodynamics = "Liquid p=K*(rho/rho0-1), zero thermal expansion, constant liquid heat capacity and integrated cold energy. Ideal vapor and homogeneous instantaneous phase equilibrium share chemical potentials. Equilibrium acoustic speed follows the isentropic derivative; no measured fuel calibration.",
            topology = "Finite mixed reservoirs at node_a/node_b have zero bulk velocity and may own compressible_fuel_chamber geometry; 1..24 ordered internal rigid cell IDs each belong to one duct. Explicit area, linear/quadratic resistance and finite thermal heat_node; all cell states observable.",
            integration = "Conservative Rusanov finite-volume mass/momentum/total-energy transport, bounded explicit CFL substeps (maximum 4096 per interval), then exact local drag decay with finite-wall heat routing. First-order numerical diffusion; each accepted substep checks total entropy. Failures preserve the complete batch.",
            momentum = "Stationary reservoir and friction-wall reactions are reported as impulse and mean force; they perform no mechanical work. Reservoir inflow kinetic energy thermalizes in the finite fluid inventory.",
            recovery = "On numerical_failure reduce step_ns, refine cell volumes, and inspect material pressure/temperature and acoustic CFL bounds. Missing or duplicate cells and incompatible properties fail validation.",
            scope = "Horizontal constant-area rigid duct, equilibrium phase change, uniform state per cell; optional shaft-driven moving mixed reservoir. No phase slip/relaxation delay, surface tension, real critical-point behavior, equilibrium nozzle transit, fired receiver coupling or actual Unity acceptance. Existing liquid-only and frozen-nozzle paths retain their own contracts."
        },
        fuel_inertial_pipe = new
        {
            component = "fuel_inertial_pipe", ports = "Distinct finite fuel nodes A/B with matching material and density; required finite thermal heat_node. No direct opening input.",
            inventory = "Rigid horizontal uniform-area line owns rho*length*area liquid mass, caloric energy and I*Q^2/2 kinetic energy, with I=rho*length/area. Line volume is additional to both vessel volumes.",
            momentum = "Signed dynamic flow, linear loss in pa_s_m3 and quadratic loss in pa_s2_m6. Midpoint momentum uses end-state finite-vessel pressures; split zero-flow events preserve gross forward/reverse transfer.",
            energy = "Donor port enthalpy leaves one vessel; mixed line enthalpy enters the other. Explicit fluid_heat_fraction routes friction heat to the line and the rest to its finite wall. Pressure work changes kinetic energy and supplies friction heat once.",
            numerics = "Pairwise backward-Euler port energy/mixing and midpoint momentum; first-order coupled refinement. Endpoint pressure discretization creates numerical caloric heating distinct from physical friction. Entropy history includes mixing and time discretization.",
            bounds = "Liquid-only endpoints and pressure-corrected liquid stability throughout the line. Material temperature/pressure, quarter-mass transfer and dt*sqrt((1/Ca+1/Cb)/I)<=0.5 bounds apply. On numerical_failure reduce step_ns and inspect supply pressure, phase and line thermal bounds; full rollback applies.",
            scope = "Constant-density incompressible liquid and well-mixed caloric line. No variable-density two-phase momentum, cavitation, acoustic waves, gravity, moving line geometry, distributed thermal fronts or measured calibration. Existing quasi-static two-phase links remain available separately."
        },
        fuel_discharge = new
        {
            component = "fuel_discharge", receiver = "finite_fuel_film", phase_mode = "frozen",
            flow = "Finite fuel-domain source to gas/film receiver. Frozen vapor mass quality and common temperature during isentropic nozzle transit; bulk endpoints re-equilibrate. Incompressible liquid and ideal pseudo-species vapor. Unique mass-flux maximum limits sonic choking; Cd scales effective throat area.",
            receiver_volume = "finite_fuel_film declares finite_volume_density in kg_m3. Accessible gas volume is cavity volume minus liquid mass/density, including gas_cylinder pressure work. Linear gas_piston coupling is unsupported.",
            energy_momentum = "Source loses stagnation enthalpy. Explicit wall_kinetic_fraction in [0,1] thermalizes jet kinetic energy at the finite stationary film wall; the rest enters receiver fluid. Report ideal fully expanded jet speed, kinetic energy and impulse. Stationary wall/housing reactions do no work and add no direct piston or needle force.",
            actuation = "Optional physical translational needle and crank valve_timing multiply the [0,1] opening command. No kg-per-cycle quota or needle_driver ownership for this component; coil voltage schedules remain explicit.",
            material = "Source/receiver require matching pure-fuel properties and density. Vapor cv equality permits only 64-epsilon conversion rounding from declared gamma. Material temperature and positive gas-volume bounds remain enforced.",
            recovery = "On numerical_failure refine step_ns and check source depletion, receiver capacity, phase temperature limits and conductance. Complete batch rollback, cancellation and fork independence apply.",
            scope = "Quasi-steady homogeneous frozen-quality nozzle reference; no local inlet inertia, finite-rate nucleation, slip, resolved spray, real-fluid critical behavior, measured nozzle exit velocity or hardware calibration."
        },
        fuel_chamber = new
        {
            component = "fuel_chamber", ports = "node_a is the rotational shaft; node_b is one exclusively owned fuel-domain chamber.",
            geometry = "Explicit minimum_reference_volume and swept_volume in m3 or l, phase in rad or deg. V0(theta)=Vmin+Vs sin^2((theta-phase)/2). Initial fuel storage matches this geometry within binary64 rounding.",
            thermodynamics = "V=V0(theta)+C p; stored energy includes fluid and C p^2/2. Closed pressure work holds mass and entropy fixed; shaft torque uses the same energy change. Material temperature, maximum pressure and positive mass bounds remain explicit.",
            coupling = "Joint projected electromechanical/cylinder/converter/hydraulic solve, including gear reactions and speculative clutch intervals. No explicit shaft torque kick. Transport surrounds mechanical work and includes homogeneous phase change during filling and delivery.",
            valves = "fuel_check_valve permits only node_a to node_b flow when upstream pressure exceeds downstream pressure. Massless zero-cracking-pressure ideal check behavior with declared finite conductance and optional opening input; no measured valve dynamics or local inertia.",
            evidence = "Shaft pressure torque, reference volume and signed work are observable. Closed-liquid and ideal-vapor references, independent entropy inversion, coupled ODE refinement, source starvation, full ledgers, replay and rollback require separate checks.",
            scope = "Incompressible liquid, ideal pseudo-species vapor and instantaneous common-temperature equilibrium. No detailed cam/piston inertia, local NPSH, sonic choking, injector discharge or measured hardware calibration."
        },
        equilibrium_fuel_network = new
        {
            domain = "fuel", node_storage = "Positive reference vessel volume in m3 or l; initial is K and position is total kg.",
            material = "Explicit density, compliance, maximum wall pressure, R, vapor cv, liquid cl, reference T/pressure, latent internal energy, temperature limits and LHV. Connected volumes require compatible pure-fuel properties.",
            restriction = "fuel_restriction: finite fuel ports, conductance in m3_s_pa and optional opening channel in [0,1]. Reference volume flow follows pressure drop; total mass uses homogeneous donor density and upstream enthalpy.",
            heat = "fuel_heat_link: finite fuel and thermal ports, conductance in w_k; conservative finite-bath heat and phase flash.",
            state = "Independent fuel mass and caloric-plus-elastic energy. Report vapor mass/void fractions, entropy, enthalpy, transferred mass/energy and full mass/fuel/energy ledgers. LHV energy stays separate.",
            integration = "Pairwise backward Euler in canonical component order, with bounded mass-energy solves and complete rollback. Entropy histories include physical mixing and time-discretization entropy; first-order refinement is checked independently.",
            scope = "Homogeneous quasi-static dissipative restrictions; no link inertia, slip, sonic choking, finite-rate nucleation, injector coupling, real-fluid mixture calibration or actual Unity acceptance. Explicit fuel_chamber components supply finite-volume pump filling and shaft work.",
            recovery = "On numerical_failure reduce step_ns and inspect conductance, vessel mass, compliance, maximum pressure and material temperature bounds. The entire failed batch and inputs remain unchanged."
        },
        at_controller = new { component = "at_controller", input = "Integral requested_gear state_code in [-1,4]; zero requests vented neutral.",
            ownership = "Owns all fill/drain pairs; write requested gear instead of owned valve fractions.",
            phases = new[] { "Neutral", "Releasing", "Applying", "Driving", "Fault" },
            faults = new[] { "None", "ReleaseTimeout", "ApplyTimeout", "LowSupplyPressure", "DirectionChangeBlocked", "ConfirmedLockLost" },
            lockup = "Optional sixth piston route with speed/dwell hysteresis; physical Released/Applying/Locked/Releasing output." },
        dct_controller = new { component = "dct_controller", input = "Integral requested_gear state_code in [-1,7]; zero is neutral.",
            ownership = "Owns both drive clutches and all eight selectors; write requested gear instead of owned engagement channels.",
            policy = "Sampled physical selector/drive lock confirmation; unloaded preselection, exclusive release/engagement ramps, neutral abort, timeout/direction faults and new-request recovery.",
            scope = "Conservative torque-interrupted handoff, ideal command actuators; no complete ECU torque blending, dog/baulk-ring hardware, calibrated TCU or comprehensive faults." },
        dual_clutch_assembly = new { topology = "Seven forward constant-mesh hubs, even-path reverse idler, two input shafts and three output/final-drive branches.",
            components = "Ordinary rotor, ideal_gear and clutch records with explicit IDs, inertias, ratios, capacities and actuator channels.",
            operation = "Selectors preselect unloaded input paths; drive-clutch handoff chooses actual torque paths. Ratios are permanent constraints, not runtime gear-number multiplication.",
            scope = "Unverified research topology/parameters. Friction selectors, prescribed schedules, no detailed dog/baulk-ring, measured actuation, complete ECU/TCU or calibrated DQ200." },
        closure_prediction = new { optional_parameter = "closure_prediction_ns", max_physical_ticks = 4096,
            sampling = "Horizon aligns to physical ticks and covers at least two sample periods. A bounded monotone bracket chooses a physical-tick cutoff before the next sample.",
            scope = "Full plant replay in separate preallocated state; zero-voltage or delayed-cutoff coil, other actuator commands held, no future external events. Real flow is never clipped.",
            evidence = "Predicted additional fuel, forecast ticks, cutoff latch and pending closing ticks are observable. Failed/cancelled prediction preserves the entire real batch." },
        needle_actuation = new { solenoid = "solenoid", stop = "travel_stop", driver = "needle_driver", gradient_unit = "h_m",
            magnetics = "L(x)=L_ref+gradient*(x-x_ref)>0. Flux state, reciprocal magnetic force, copper heat and electrical work use an energy-conjugate discrete gradient.",
            flow = "Needle position sets actual nozzle opening. Fluid can continue after target/window closure or reversal; actual delivery is not clipped to requested dose.",
            control = "Sampled forward-window/delivered-dose feedback owns coil voltage; write the injector kg request. Held voltage, sampled dose and every physical history share integer clocks, rollback and forks.",
            scope = "Pressure-balanced needle, constant R and linear unsaturated inductance. No nonlinear magnetic maps, hysteresis/eddy losses, flyback/PWM hardware, axial fluid force or calibrated actuation." },
        liquid_rail_return = new { component = "liquid_rail_return", valve = "hydraulic_relief",
            flow = "Explicit exclusive one-way relief from rail to the feed source at prescribed inlet pressure or coupled finite headspace pressure. Unregistered fluid paths reject.",
            thermal = "Simultaneous rail/tank caloric mixing. Explicit fraction [0,1] of valve loss travels with returned fuel; the remainder follows the valve heat route.",
            evidence = "Returned mass, caloric/chemical energy, carried fluid heat and mean flow remain observable. Research valve law; no measured regulator, cavitation or liquid boiling model." },
        liquid_fuel_tank = new { component = "liquid_fuel_tank", feed_parameter = "tank_component",
            headspace = new { optional_parameter = "headspace", capacity_unit = "m3", gas_node = "Finite gas node with omitted storage; tank capacity minus liquid volume owns it.",
                pressure_work = "Coupled finite gas pressure sets pump inlet and relief return pressure; its adiabatic work is internal, not an external reservoir source.",
                phase_equilibrium = new { optional_boolean = "phase_equilibrium", material = "Reuse the paired film's phase_equilibrium reference, with matching tracked headspace R/cv/LHV/stoichiometry. The tank adds p/rho to liquid chemical potential and resolves finite liquid volume.",
                    initial = "Declare common gas/liquid temperature and pressure-corrected saturated vapor for a wet tank; a dry tank is at or below saturation. Total inventory density is below liquid density by a representable margin.",
                    observables = new[] { "evaporated_fuel_mass", "condensed_fuel_mass", "signed mass_flow", "vapor_partial_pressure", "saturation_pressure", "cavitation_margin" },
                    integration = "Bounded constant-U,V flash around gas transport and the conserving pump/return solve. Histories count physical-tick net phase transfer; gas vents carry fuel and chemical energy. Coupled refinement evidence is first order.",
                    pickup = "The pump draws separated liquid only; dry forward rotation delivers no liquid. Bubble entrainment, two-phase pump/rail transport and local NPSH remain unsupported." },
                vent = "Explicit existing gas_orifice and gas_heat_link paths; no implicit ambient clamp.",
                observables = new[] { "pressure", "fill_fraction", "hydraulic_work", "gas mass", "gas internal_energy", "gas volume" },
                interval = "Accepted net withdrawal is at most one quarter of the old headspace volume; refine ticks for unresolved transport or capacity failure." },
            inventory = "Finite mixed liquid mass, caloric and chemical storage. Prescribed inlet pressure applies without headspace; geometric headspace owns the coupled pressure. Return flow mixes current rail temperature.",
            filling = "Interval-average fill fraction limits positive displacement flow by remaining inventory and scales shaft reaction with the same work-conjugate displacement. Dry forward rotation transfers no fluid work.",
            scope = "Optional rigid capacity and ideal-gas pressure work, with explicit vents/heat paths and optional finite-volume phase equilibrium. Without headspace the prescribed inlet pressure-work boundary remains. Slosh, real-fluid mixtures, cavitating pump transport, measured filling dynamics and calibrated hardware remain open." },
        liquid_fuel_injector = new { component = "liquid_fuel_injector", source = "Finite compliant liquid inventory; absolute pressure falls with discharged volume.",
            input_unit = "kg", density_unit = "kg_m3", compliance_unit = "m3_pa",
            delivery = "Forward cycle quota is latched once. Exact fixed-receiver pressure-head decay limits delivery by pressure, finite inventory and remaining dose.",
            energy = "Rail caloric/chemical and pressure energy are stored. Released pressure work equals nozzle heat plus exported receiver pressure work. Only liquid joins the film; evaporation remains separate.",
            scope = "Constant density/compliance/caloric properties; negligible liquid receiver volume with explicit exported displacement work. No pump/refill, needle/electrical actuation, spray/cavitation or calibrated hardware." },
        fuel_film = new { component = "fuel_film", receiver = "Tracked gas", wall = "Finite thermal node",
            phases = "Default: analytic finite-bath heating, prescribed saturation plateau, evaporation and dryout. Optional phase_equilibrium adds reversible liquid/vapor and thermal equilibrium; reaction still consumes vapor only.",
            energy = "Latent input is internal-energy difference in j_kg. Liquid phase offset matches the receiver vapor cv at saturation; signed liquid thermal energy is valid.",
            units = new { mass = "kg", temperature = "k", specific_heat = "j_kg_k", latent_internal_energy = "j_kg", conductance = "w_k" },
            integration = "Symmetric film/gas/mechanics/gas/film split; reverse film order on the second half-step. Other wall heat sources use the explicit outer-tick wall temperature and retain first-order coupling accuracy.",
            phase_equilibrium = new { required_parameters = new[] { "reference_pressure", "minimum_temperature", "maximum_temperature" }, pressure_units = new[] { "pa", "bar" }, temperature_unit = "k",
                material = "The declared saturation_temperature and latent_internal_energy define the reference. Constant liquid heat capacity and receiver R/cv determine a consistent saturation curve; one film owns each equilibrium receiver.",
                advance = "Conserving bounded scalar flash at fixed total fuel, volume and internal energy, with finite-wall backward Euler. Gas, liquid and wall coupling has first-order refinement evidence. Fully vaporized gas may superheat after complete evaporation within the declared curve interval.",
                observables = new[] { "condensed_fuel_mass", "evaporated_fuel_mass", "vapor_partial_pressure", "signed mass_flow", "saturation_pressure", "cavitation_margin" },
                pressure_roundoff = "64 * 2^-52 * max(p, p_sat); reported margins are not clamped. Bulk saturation is not a local-flow or pump NPSH model.",
                histories = "Evaporated and condensed histories accumulate positive and negative net phase transfer per complete physical tick; signed mass_flow retains that tick net rate.",
                supply = "Liquid rail and inlet pressure minus saturation pressure is observable. A negative wet-inventory margin rejects the entire batch; raise pressure or lower liquid temperature. Vapor bubbles and cavitating pump flow are not modeled." },
            scope = "Negligible liquid displacement and constant caloric properties. Optional equilibrium uses one ideal pseudo-species with the receiver gas constant; multicomponent fuel, finite-rate phase kinetics, resolved spray and measured calibration remain open." },
        gas_fuel_injector = new { component = "gas_fuel_injector", source = "Finite tracked gas rail; pressure-dependent one-way fuel/enthalpy transfer.", input_unit = "kg",
            quota = "Requested fuel dose is latched once at each forward metering window. Mid-window writes apply to the next cycle; reversal cannot reissue an observed cycle quota.",
            limiter = "One half-step fuel-rate ceiling preserves the per-cycle budget. The same flow factor transports total mass, constituents and upstream thermal enthalpy.",
            limits = new { maximum_crank_travel = "min(0.25 rad,duration/8)", representable_cycle_ordinal = "abs(cycle)<2^52", nonnegative_dose = true },
            evidence = "Delivered-cycle/total fuel, requested-cycle dose and mean delivered flow are observable. Tool success does not imply the requested dose was delivered.",
            scope = "Ideal gaseous metering and common constant R/gamma/LHV; no liquid spray, evaporation, needle dynamics, rail pump/tank liquid physics or calibrated gasoline injector." },
        gas_piston = new { component = "gas_piston", motion_domain = "translational", geometry = "V=V_reference-compression_direction*area*(x-x_reference); direction is -1 or 1.",
            thermodynamics = "Finite ideal-gas mass/internal energy; adiabatic discrete pressure work, explicit absolute reference-pressure work, existing gas ports and wall heat links.",
            integration = "One shared coordinate for gas and hydraulic piston forces, analytic gas force Jacobian and stable small-travel series; up to 25% current gas-volume change per interval.",
            units = new { area = "m2", reference_volume = "m3", reference_position = "m", reference_pressure = "pa" },
            scope = "Constant-caloric ideal gas, explicit separator mass/damping and compliant hydraulic stroke ends; no bladder geometry, seal friction, cavitation, gas dissolution or OEM calibration." },
        hydraulic_spool_valve = new { component = "hydraulic_spool_valve", owner = "piston_component", position_unit = "m", coefficient_unit = "m3_s_sqrt_pa",
            metering = "opening=clamp((x-closed_position)/(full_open_position-closed_position),0,1); signed travel permits reversed lands.",
            integration = "Position and pressure evaluated at the same joint midpoint, with analytic pressure and land-position derivatives; no engagement or opening command channel.",
            physics = "Pressure-balanced metering land; passive bidirectional turbulent restriction heat, explicit pressure-actuator piston, mass, spring/damping and stroke ends.",
            scope = "No axial jet force, seal friction, cavitation, viscosity/temperature maps or calibrated valve geometry." },
        hydraulic_piston = new { component = "hydraulic_piston", slider_domain = "translational", mass_unit = "kg", velocity_unit = "m_s", stiffness_unit = "n_m", damping_unit = "n_s_m",
            pressure_force = "A_front*p_front-A_back*p_back", volume = "Front expansion draws A_front*dx; back contraction delivers A_back*dx; swept and compliant reference volumes share the ledger.",
            contact = "Unilateral elastic pad at contact_position, plus compliant nominal stroke ends; discrete potential gradients conserve pressure/contact work.",
            clutch = "piston_clutch capacity=friction*surfaces*radius*pad force. Pressure alone cannot engage a clutch before pad clearance closes.",
            integration = "Joint midpoint/discrete-gradient piston, fluid pressure, motor/converter/cylinder and clutch constraints; contact capacity refreshed within constraint iterations.",
            recovery = "Negative accepted gauge pressure rejects the whole batch. Inspect valve supply, slider mass/damping, areas/compliance and tick resolution; no cavitation clamp.",
            scope = "Constant effective fluid compliance, explicit slider mass, linear return spring/damping, elastic pad and compliant ends. No cavitation, dry seal friction, plate flexural modes, wear or OEM calibration." },
        battery = new { domain = "battery", capacity_units = new[] { "c", "ah" }, capacitance_unit = "f", state_of_charge_min = 0, state_of_charge_max = 1,
            model = "Affine OCV/SOC, explicit series resistance and one polarization RC branch; positive current discharges charge inventory.",
            energy = "Chemical energy Q*(V_empty*z+0.5*(V_full-V_empty)*z^2), polarization C*v_p^2/2; series/polarization and accessory heat share the ledger. Battery motor power is internal, not external source_work.",
            motor = "battery_motor: node_a=shaft, node_b=battery; duty in [-1,1], motor voltage=duty*bus voltage, battery current=duty*motor current",
            accessory = "resistive_load: explicit positive resistance and opening in [0,1] on a battery bus",
            integration = "Held duty/load inputs update simulation-owned coupled midpoint factors, including gear, cylinder, converter and clutch responses.",
            recovery = "SOC outside [0,1], negative bus voltage or nonfinite state rejects the whole batch. Shorten the step or change duty/load/initial charge; no silent capacity clamp.",
            scope = "Research equivalent circuit and ideal averaged bidirectional duty conversion. No PWM switching, contactors, charging/BMS strategy, ageing, temperature-dependent OCV or calibrated chemistry." },
        pressure_duty_controller = new { target = "battery_motor duty input", gain_units = new[] { "fraction_pa", "fraction_pa_s" }, output_range = "Explicit bounds within [-1,1]",
            ownership = "Owned duty cannot be written directly; use pressure_setpoint. Integral duty and held command share sample clock, rollback and fork semantics." },
        pressure_controller = new { component = "pressure_controller", sensor = "node_a=hydraulic gauge pressure", input = "pressure_setpoint in pa or bar",
            target = "parameters.target_channel owns a dc_motor voltage input; that channel cannot be written externally",
            sampling = "Samples at time zero and integer multiples of sample_period_ns; period 1 ns..1 s and tick-aligned. Holds output between samples.",
            integration = "I_candidate=I+Ki*sample_period_s*error; first sample preserves initial I. Conditional integration rejects increments further into voltage saturation.",
            units = new { proportional_gain = "v_pa", integral_gain = "v_pa_s", voltage_limits = "v", integral_state = "v" },
            state = "Last sampled pressure/error, integral voltage and held command share hashes, forks, cancellation and whole-batch rollback.",
            scope = "Ideal sampled pressure measurement and explicit voltage limits. No battery, sensor filtering/delay, PWM/current-loop dynamics or complete ECU/TCU." },
        hydraulic_pump = new { component = "hydraulic_pump", displacement_unit = "m3_rad", ports = "node_a=shaft; node_b=outlet; parameters.inlet_node=inlet or zero reservoir",
            equation = "Q=D*omega; shaft reaction=-D*(p_out-p_in); fluid power=-shaft reaction*omega",
            relief = "hydraulic_relief: Q=G*max(p_a-p_b-cracking_pressure,0); heat=Q*(p_a-p_b)",
            integration = "Joint midpoint pump, pressure, converter and cylinder solve; pressure-clutch capacities refreshed within the constraint iteration.",
            newton_iterations = 24, line_search_iterations = 12,
            outputs = "Last-tick mean inlet-to-outlet volume flow, shaft reaction and shaft-to-fluid power; cumulative signed hydraulic_work. Global hydraulic_work counts only reservoir work.",
            scope = "Ideal reversible displacement with explicit attached shaft inertia. No inferred leakage, drag, check valve, cavitation, spool dynamics or calibration." },
        pump_assembly = new { components = new[] { "hydraulic_pump", "hydraulic_resistance", "shaft" },
            net_flow = "D*omega-G*(p_out-p_in)", shaft_reaction = "-D*(p_out-p_in)-B*omega",
            losses = "G*(p_out-p_in)^2+B*omega^2; explicit thermal sinks or heat rejection",
            leakage_unit = "m3_s_pa", friction_unit = "nm_s_rad",
            electric_supply = "dc_motor on the pump shaft: RL current, back EMF, torque and copper heat; voltage is an explicit input",
            scope = "Constant supplied loss coefficients and explicit component IDs. No inferred efficiencies, battery, voltage controller, temperature-dependent viscosity or OEM calibration." },
        hydraulics = new { pressure_reference = "nonnegative_gauge_common_tank", storage = "linear_reference_volume_compliance_m3_per_pa",
            restrictions = new[] { "linear_conductance", "regularized_turbulent_coefficient", "one_way_linear_relief" }, opening_min = 0, opening_max = 1, friction_surfaces_max = 128,
            energy = "Stored energy C*p^2/2; reservoir work p_res*volume_in; restriction loss Q*delta_p. Routed thermal heat and global energy ledger share the accepted transfers.",
            volume_ledger = "Reference-volume inventory C*p; not a full variable-density liquid mass model.",
            newton_iterations = 24, line_search_iterations = 16, pressure_absolute_tolerance_pa = 2e-7, pressure_rounding_epsilon_multiplier = 64,
            pressure_clutch = "clamp=max(area*pressure-preload,0); capacity=friction*surfaces*effective_radius*clamp; pressure comes from the connected compliance node",
            integration = "Midpoint hydraulic flow and pressure-derived interval clutch capacities; internal clutch trials include hydraulic state and ledgers.",
            recovery = "On numerical_failure reduce step_ns and inspect compliance, valve coefficients, pressure scales and capacity geometry. Negative final gauge pressure rejects the entire batch; no cavitation clamp.",
            scope = "Constant effective compliance and rigid-contact pressure clutch. No internal pump losses/dynamics, piston stroke/inertia, gas accumulator law, cavitation, viscosity/temperature feedback, automatic valve controller or OEM calibration." },
        converter = new { component = "torque_converter", ports = new[] { "pump", "turbine" }, stator = "stationary_ground_reaction",
            maps = new[] { "pump_positive", "pump_negative", "turbine_positive", "turbine_negative" },
            reference_member = "larger_absolute_speed_pump_on_tie", speed_ratio_min = -1, speed_ratio_max = 1,
            coefficient_unit = "nm_s2_rad2", max_components = CompiledModel.MaxConverters, max_points_per_map = ConverterMap.MaxPoints,
            interpolation = "piecewise_linear_coefficient_and_torque_ratio_passive_between_knots", equal_speed = "zero_fluid_torque",
            newton_iterations = 24, line_search_iterations = 12, speed_absolute_tolerance_rad_s = 2e-12, speed_rounding_epsilon_multiplier = 64,
            modes = new { stopped = 0, pump_positive = 1, pump_negative = 2, turbine_positive = 3, turbine_negative = 4 },
            outputs = "Last-tick mean pump/turbine/stator torque and fluid heat power; cumulative fluid heat; current speed ratio and reference-member code. Initial mean outputs are zero.",
            integration = "Joint implicit midpoint converter/cylinder solve with gear projection and clutch events. Lockup uses a separate parallel clutch.",
            recovery = "On numerical_failure reduce step_ns and inspect map slopes, speed/inertia scales and clutch constraints. Failed or cancelled batches commit nothing.",
            scope = "Quasi-steady passive maps. No fluid inertia, fill/pressure dynamics, rotating stator, temperature fade, hydraulic actuation, automatic shifts or measured calibration." },
        gears = new { ideal_gear_relation = "omega_a = ratio * omega_b", planetary_relation = "omega_a + ratio * omega_b = (1 + ratio) * omega_c",
            planetary_ports = new[] { "sun", "ring", "carrier" }, initial_speed_policy = "require_compatible_no_impulse",
            phase_policy = "preserve_initial_relative_phase", redundant_constraints = "reject_at_compile",
            reaction_outputs = "last_tick_mean_torque_on_each_rotor", initial_reactions = "zero_before_first_tick",
            normalized_speed_residual_absolute_tolerance = 2e-12, speed_rounding_epsilon_multiplier = 512,
            normalized_phase_residual_absolute_tolerance = 2e-10, phase_rounding_epsilon_multiplier = 1024,
            scope = "Permanent massless lossless constraints with explicit attached inertias. No mesh losses, backlash, hydraulic actuator or TCU." },
        clutch = new { input_quantity = "engagement", input_min = 0, input_max = 1, max_intervals_per_tick = 32, root_iterations = 56, constraint_iterations = 256,
            modes = new { disengaged = 0, locked = 1, slipping_positive = 2, slipping_negative = 3 },
            outputs = "Actual slip speed; last interval mode; last-tick mean torque and heat power; cumulative friction heat. Initial torque/power are zero. Inputs do not rewrite the preceding tick's outputs.",
            integration = "Implicit midpoint constrained torques and coupled cylinder work, with bounded internal slip-zero bracketing and thermal routing. Nonlinear breakaway uses interval-average demand; refine ticks near transitions.",
            recovery = "On numerical_failure, reduce step_ns and recreate the session; inspect inertia/ratio scales, redundant constraints and capacity schedules. The failed or cancelled call commits no physical state, phase, heat or input changes.",
            scope = "Constant static/sliding torque capacities scaled by engagement. No hydraulics, wear, temperature fade, transmission controller or calibration." },
        cylinder_solver = new { max_angle_step_rad = 0.25, max_iterations = 16,
            recovery = "On numerical_failure, reduce step_ns and recreate the model/session; inspect speed, inertia and gas parameters. The failed call commits nothing.",
            scope = "Sealed ideal gas, constant mass and gamma, adiabatic compression/expansion. No combustion, valves, wall heat transfer or piston inertia." },
        gas_solver = new { max_substeps_per_tick = 4096, target_relative_change = 0.02, max_corrected_relative_change = 0.25,
            opening_min = 0, opening_max = 1, moving_cylinder_max_angle_step_rad = 0.25,
            integration = "Moving chambers and crank-timed restrictions use symmetric flow / crank-work / flow splitting; wall coupling is first order. Models without those features retain their previous stepping.",
            recovery = "On numerical_failure, reduce step_ns and recreate the model/session; inspect flow area, volume, conductance and initial conditions. The failed call commits nothing.",
            scope = "Fixed volumes and crank-coupled moving chambers with constant ideal-gas R/gamma, bidirectional restrictions, fixed reservoirs and wall links. Connected volumes must share gas constant and gamma. Crank-angle opening profiles are supported. Optional premixed fuel/air/product tracking and prescribed Wiebe combustion. No detailed chemistry or mechanical valve-train dynamics." },
        valve_timing = new { component = "gas_orifice", property = "valve_timing", cycle_degrees = new[] { 360, 720 },
            profile = "sin_squared", input_quantity = "peak_opening", output_quantity = "effective_opening",
            min_duration_rad = CrankValveProfile.MinimumDurationRadians, max_travel_rad = 0.25, duration_samples_min = 8,
            recovery = "On numerical_failure, reduce step_ns so crank travel and endpoint-speed travel per tick stay within min(0.25 rad, duration_angle/8). The failed call commits nothing." },
        combustion = new { component = "premixed_combustion", model = "prescribed_wiebe", constituents = new[] { "fuel", "fresh_air", "products" },
            input_quantity = "burn_multiplier", input_min = 0, input_max = 1, duration_samples_min = 32, max_heat_fraction_per_tick = .25,
            energy = "Gas internal energy is thermal. Chemical energy is unburned fuel mass times LHV. Reservoir enthalpy includes both; reaction converts chemical energy internally.",
            direction = "Only crank angles beyond the recorded forward frontier burn; reversing or retracing cannot release heat twice. Disabled angles are passed without catch-up.",
            scope = "All constituents share the gas node's fixed R and gamma. Fuel and fresh air limit reaction stoichiometrically. Prescribed burn profile, not kinetics, knock, emissions or calibration." },
        workflow = new[] { "get_model_schema", "get_example_model", "validate_model", "run_experiment", "export_model_asset",
            "create_session", "set_inputs", "step_session", "read_snapshot", "fork_session", "close_session" },
        semantics = new
        {
            time = "Integer nanoseconds. Session times, revisions and channel IDs are decimal strings to avoid JSON precision loss.",
            writes = "Use the revision returned by the last successful call. Stale revisions never mutate state. Read after any transport interruption.",
            atomicity = "Input submission and each step call are individually atomic. Failed or cancelled steps preserve all state.",
            scope = "Sessions belong to this local server process; shutdown discards them. No Unity Editor is needed.",
            evidence = "A passing experiment checks the declared KPIs and replay; it does not establish physical calibration."
        }
    });

    private static JsonElement Resource(string name)
    {
        using var stream = typeof(AgentWorkspace).Assembly.GetManifestResourceStream(name)!;
        using var document = JsonDocument.Parse(stream);
        return document.RootElement.Clone();
    }
    public static AgentReply ModelSchema() => AgentReply.Success(Resource("power.model.schema.json"));
    public static AgentReply ExampleModel(string name = "electrothermal")
    {
        var lab = LaboratoryCatalog.Entries.FirstOrDefault(entry => entry.AgentExample && entry.Name == name);
        if (lab is null)
            return AgentReply.Failure("unknown_example",
                "Available examples: " + string.Join(", ", LaboratoryCatalog.Entries.Where(entry => entry.AgentExample).Select(entry => entry.Name)) + ".",
                field: "name");
        using var document = JsonDocument.Parse(LaboratoryCatalog.ReadSource(lab.Name));
        return AgentReply.Success(document.RootElement);
    }

    private static AgentReply Guard(Func<AgentReply> work)
    {
        try { return work(); }
        catch (ModelCompileException e) { return AgentReply.Failure("model_" + e.Code.ToString().ToLowerInvariant(), e.Message, objectId: e.ObjectId, field: e.Field); }
        catch (JsonException e) { return AgentReply.Failure("invalid_json", e.Message, field: e.Path); }
        catch (OperationCanceledException) { return AgentReply.Failure("cancelled", "Operation cancelled; no session changes were committed.", true); }
        catch (Exception e) when (e is ArgumentException or FormatException or OverflowException)
        { return AgentReply.Failure("invalid_argument", e.Message); }
    }

    private static object Describe(CompiledModel model) => new
    {
        fingerprint = model.Fingerprint.ToString("x16"), step_ns = model.StepNanoseconds.ToString(CultureInfo.InvariantCulture),
        node_count = model.NodeCount, component_count = model.ComponentCount, state_count = model.StateCount,
        fidelity = model.Fidelity, calibration = model.Calibration,
        channels = model.Channels.Select(c => new
        {
            channel = c.Id.ToString(CultureInfo.InvariantCulture), object_id = c.ObjectId,
            direction = c.IsInput ? "input" : "output", unit = c.Unit.ToString(), quantity = c.Quantity
        }).ToArray()
    };

    public static AgentReply ValidateModel(JsonElement document) => Guard(() =>
    {
        var parsed = ModelDocument.Parse(document.GetRawText());
        return AgentReply.Success(new { model = Describe(ExperimentRunner.Validate(parsed)), source_sha256 = parsed.SourceSha256 });
    });

    public static AgentReply RunExperiment(JsonElement document, bool includeSamples = false, CancellationToken cancellationToken = default) => Guard(() =>
    {
        var report = ExperimentRunner.Evaluate(ModelDocument.Parse(document.GetRawText()), cancellationToken);
        // The default report remains small enough for a model context. Full traces are opt-in.
        return AgentReply.Success(new
        {
            passed = report.Passed, report.Schema, report.Runtime, report.Machine, report.SourceSha256, report.Model,
            report.Replay, report.Checks, report.ElapsedSeconds,
            final_sample = report.Samples[^1], samples = includeSamples ? report.Samples : null
        });
    });

    public static AgentReply ExportModelAsset(JsonElement document, string name = "Power model") => Guard(() =>
    {
        var asset = ModelDocument.Parse(document.GetRawText()).ToAsset(name);
        byte[] bytes = AssetCodec.Encode(asset);
        return AgentReply.Success(new
        {
            format = AssetCodec.FormatName, file_name = "model.powerasset", asset.Name, byte_count = bytes.Length,
            model_fingerprint = asset.Model.Fingerprint.ToString("x16"), source_sha256 = asset.SourceSha256,
            asset_sha256 = Convert.ToHexStringLower(SHA256.HashData(bytes)), encoding = "base64", content = Convert.ToBase64String(bytes),
            use = "Decode content to a .powerasset file inside Unity/Assets, then select it in the Studio. The service has not written a file.",
            calibration = asset.Model.Calibration
        });
    });

    public AgentReply CreateSession(JsonElement document) => Guard(() =>
    {
        var model = ExperimentRunner.Validate(ModelDocument.Parse(document.GetRawText()));
        lock (_gate)
        {
            if (_sessions.Count >= MaxSessions) return AgentReply.Failure("session_capacity", "Close a session before creating another.");
            string id = Guid.NewGuid().ToString("N");
            var session = new Session(model.CreateSimulation());
            _sessions.Add(id, session);
            return AgentReply.Success(new { session_id = id, model = Describe(model), snapshot = Snapshot(session) });
        }
    });

    // The workspace serializes access so compare-revision and mutation form one transaction.
    // Independent workspaces can run in parallel, and standalone experiment runs don't hold this gate.
    private AgentReply Use(string id, string? expectedRevision, Func<Session, AgentReply> action, bool readOnly = false) => Guard(() =>
    {
        lock (_gate)
        {
            if (!_sessions.TryGetValue(id, out var session)) return AgentReply.Failure("unknown_session", "Session is absent or closed. Create a new session.");
            if (!readOnly && expectedRevision is null) return AgentReply.Failure("invalid_argument", "An expected revision is required for mutations.");
            if (expectedRevision is not null && expectedRevision != session.Revision.ToString(CultureInfo.InvariantCulture))
                return AgentReply.Failure("revision_conflict", "Read the snapshot, then use its current revision.", true,
                    revision: session.Revision.ToString(CultureInfo.InvariantCulture));
            return action(session);
        }
    });

    private static object Snapshot(Session session, string[]? requestedChannels = null)
    {
        HashSet<ulong>? selected = null;
        if (requestedChannels is not null)
        {
            selected = requestedChannels.Select(ParseInteger).ToHashSet();
            var known = session.Simulation.Model.Channels.Where(c => !c.IsInput).Select(c => c.Id).ToHashSet();
            if (selected.Count != requestedChannels.Length || !selected.IsSubsetOf(known))
                throw new ArgumentException("Requested channels must be unique known output IDs.");
        }
        var snapshot = session.Simulation.ReadSnapshot(session.Buffer);
        return new
        {
            revision = session.Revision.ToString(CultureInfo.InvariantCulture),
            time_ns = snapshot.TimeNanoseconds.ToString(CultureInfo.InvariantCulture), state_hash = snapshot.StateHash.ToString("x16"),
            values = session.Buffer.Where(v => selected is null || selected.Contains(v.Channel)).Select(v => new
            { channel = v.Channel.ToString(CultureInfo.InvariantCulture), value = v.Value }).ToArray()
        };
    }

    private static ulong ParseInteger(string value) => ulong.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out ulong result)
        ? result : throw new ArgumentException("Expected an unsigned integer encoded as a decimal string.");

    public AgentReply ReadSnapshot(string id, string[]? channels = null) => Use(id, null,
        s => AgentReply.Success(Snapshot(s, channels)), readOnly: true);

    public AgentReply SetInputs(string id, string expectedRevision, ChannelInput[] values) => Use(id, expectedRevision, s =>
    {
        if (values is null || values.Length == 0 || values.Length > CompiledModel.MaxComponents || values.Any(v => v is null))
            throw new ArgumentException("Provide 1..64 input values.");
        var parsed = values.Select(v => new Scalar(ParseInteger(v.Channel), v.Value)).ToArray();
        var status = s.Simulation.SubmitInputs(parsed);
        if (status == SimulationStatus.ControlledInput)
            foreach (var value in parsed)
                if (s.Simulation.Model.TryGetControlCommand(value.Channel, out var command))
                    return AgentReply.Failure("controlled_input", $"Input channel {value.Channel} is controller-owned. Write {command.Quantity} on channel {command.Id} ({command.Unit}) instead; state and revision are unchanged.",
                        revision: s.Revision.ToString(CultureInfo.InvariantCulture));
        if (status != SimulationStatus.Ok) return Status(status, s);
        ++s.Revision;
        return AgentReply.Success(Snapshot(s));
    });

    public AgentReply StepSession(string id, string expectedRevision, string deltaNanoseconds, CancellationToken cancellationToken = default) =>
        Use(id, expectedRevision, s =>
        {
            var status = s.Simulation.Step(ParseInteger(deltaNanoseconds), cancellationToken);
            if (status != SimulationStatus.Ok) return Status(status, s);
            ++s.Revision;
            return AgentReply.Success(Snapshot(s));
        });

    private static AgentReply Status(SimulationStatus status, Session s) => AgentReply.Failure(
        JsonNamingPolicy.SnakeCaseLower.ConvertName(status.ToString()),
        status == SimulationStatus.NumericalFailure
            ? "Numerical solve failed; state and revision are unchanged. Reduce step_ns and recreate the model/session. For cylinders keep crank travel below 0.25 rad per interval; for gas networks inspect flow area, volume, conductance and initial conditions. Timed valves require crank travel per interval <= min(0.25 rad, duration_angle/8). Premixed combustion also requires travel <= min(0.25 rad, burn duration/32) and heat release <= 25% of pre-burn thermal energy. For hydraulics inspect compliance, valve coefficients, gauge pressures and actuator geometry; reduce step_ns if pressures become negative. For equilibrium fuel, keep the wet phase inside its declared temperature interval and liquid rail/inlet pressure at or above saturation; increase supply pressure or lower liquid temperature if cavitation starts. For fuel-domain networks inspect positive mass, maximum wall pressure, material temperature limits, restriction conductance and moving-chamber geometry/angle intervals; these homogeneous restrictions do not resolve choking or pump filling. For finite-volume equilibrium tanks also keep total inventory density below liquid density, resolve gas heat/vent intervals, and use matching tracked gas properties and declared material temperatures. For closure prediction inspect the aligned finite horizon, available integer time and monotone cutoff bracket; reduce the sample period/horizon when control assumptions fail. For solenoids keep L(x)>0, resolve needle travel and inspect R/L/gradient and stroke scales; reducing step_ns also resolves controller/closing dynamics. For converters inspect map slopes and speed/inertia scales. For ideal gears inspect constraint rank and inertia/ratio scales. For clutches inspect inertia/ratio scales, redundant constraints, capacity schedules and the bounded interval/constraint limits in capabilities."
            : status == SimulationStatus.ControlledInput ? "This actuator input is owned by a pressure controller. Write its pressure_setpoint input instead; state and revision are unchanged."
            : "Operation rejected; session state and revision are unchanged. Inspect capabilities, channels and fixed step before retrying. Gas openings, burn multipliers and clutch engagement must be finite fractions in [0, 1]; pressure setpoints must be nonnegative.",
        status is SimulationStatus.Cancelled or SimulationStatus.Busy, revision: s.Revision.ToString(CultureInfo.InvariantCulture));

    public AgentReply ForkSession(string id, string expectedRevision) => Use(id, expectedRevision, s =>
    {
        if (_sessions.Count >= MaxSessions) return AgentReply.Failure("session_capacity", "Close a session before creating another.");
        string branchId = Guid.NewGuid().ToString("N");
        var branch = new Session(s.Simulation.Fork());
        _sessions.Add(branchId, branch);
        return AgentReply.Success(new { session_id = branchId, parent_session_id = id, model = Describe(branch.Simulation.Model), snapshot = Snapshot(branch) });
    });

    public AgentReply CloseSession(string id, string expectedRevision) => Use(id, expectedRevision, _ =>
    {
        _sessions.Remove(id);
        return AgentReply.Success(new { session_id = id, closed = true });
    });
}
