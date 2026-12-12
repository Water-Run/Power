// Copyright (C) 2026 Power! contributors
// Licensed under GPL-3.0-or-later with the Unity Linking Exception.
// See COPYING.NOTICE, LICENSE, and UNITY-LINKING-EXCEPTION.md in the repository root.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Power.Assets;
using Power.Core;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace Power.Studio
{
    [DisallowMultipleComponent]
    public sealed class PowerStudio : MonoBehaviour
    {
        // Unity schedules presentation work; the model owns its integer simulation clock.
        public const ulong PresentationStepNanoseconds = 20_000_000;
        private const ulong MaxPresentationTicks = 2000;
        [SerializeField] private PowerModelAsset modelAsset;
        private readonly List<Material> _materials = new List<Material>();
        private readonly Dictionary<uint, Transform> _rotors = new Dictionary<uint, Transform>();
        private sealed class PistonVisual
        {
            internal Transform Piston;
            internal Vector3 Top;
            internal double StrokeMeters;
            internal double MinimumMeters;
        }
        private readonly Dictionary<uint, PistonVisual> _pistons = new Dictionary<uint, PistonVisual>();
        private readonly Dictionary<uint, PistonVisual> _sliders = new Dictionary<uint, PistonVisual>();
        private sealed class ValveVisual
        {
            internal Transform Stem;
            internal Vector3 Closed;
        }
        private readonly Dictionary<uint, ValveVisual> _valves = new Dictionary<uint, ValveVisual>();
        private sealed class CombustionVisual
        {
            internal Material Surface;
            internal double PreviousHeat;
            internal ulong PreviousTime;
        }
        private readonly Dictionary<uint, CombustionVisual> _combustors = new Dictionary<uint, CombustionVisual>();
        private readonly Dictionary<uint, Material> _clutchMaterials = new Dictionary<uint, Material>();
        private readonly Dictionary<uint, Material> _thermalMaterials = new Dictionary<uint, Material>();
        private readonly Dictionary<ulong, TextField> _inputFields = new Dictionary<ulong, TextField>();
        private readonly Dictionary<ulong, double> _inputValues = new Dictionary<ulong, double>();
        private readonly Dictionary<ulong, int> _valueIndices = new Dictionary<ulong, int>();
        private readonly Dictionary<ulong, Label> _outputLabels = new Dictionary<ulong, Label>();
        private PowerAsset _asset;
        private AssetPlayback _playback;
        private Simulation _simulation;
        private Scalar[] _values;
        private SnapshotInfo _snapshot;
        private GameObject _world;
        private GameObject _ui;
        private PanelSettings _panel;
        private Camera _camera;
        private ulong _firstCurrent, _firstTemperature;
        private ChannelInfo _primary, _comparison;
        private Label _plotRange;
        private Label _timeLabel;
        private Label _stateLabel;
        private Label _primaryLabel;
        private Label _comparisonLabel;
        private Label _currentLabel;
        private Label _temperatureLabel;
        private Label _balanceLabel;
        private Button _pauseButton;
        private TelemetryPlot _plot;
        private bool _running;
        private int _displayEvent;
        private string _outcome = "";
        private double _nextTelemetryTime;
        private float _yaw;
        private float _pitch;
        private float _distance;
        private int _dragPointer = -1;
        private Vector2 _lastPointer;

        public ulong SimulationTimeNanoseconds => _snapshot.TimeNanoseconds;
        public ulong StateHash => _snapshot.StateHash;
        public bool IsRunning => _running;
        public string ModelName => _asset == null ? "" : _asset.Name;

        public void SetModelAsset(PowerModelAsset source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            source.Load(); // Validate before replacing a running laboratory.
            bool rebuild = Application.isPlaying && isActiveAndEnabled;
            if (rebuild) OnDisable();
            modelAsset = source;
            if (rebuild) OnEnable();
        }

        private void OnEnable()
        {
            _yaw = -25;
            _pitch = 26;
            _distance = 12;
            _dragPointer = -1;
            try
            {
                var source = modelAsset != null ? modelAsset : Resources.Load<PowerModelAsset>("Electrothermal");
                if (source == null) throw new InvalidOperationException("No model asset. Run tools/Build.cs build or assign a .powerasset to the Studio.");
                _asset = source.Load();
                _values = new Scalar[_asset.Model.OutputCount];
                _asset.Model.CreateSimulation().ReadSnapshot(_values);
                for (int i = 0; i < _values.Length; ++i) _valueIndices.Add(_values[i].Channel, i);
                _firstCurrent = FirstOutput("current");
                _firstTemperature = FirstOutput("temperature");
                BuildWorld();
                BuildInterface();
                ResetSimulation();
            }
            catch (Exception error)
            {
                _running = false;
                Debug.LogException(error, this);
                enabled = false;
            }
        }

        private void OnDisable()
        {
            _running = false;
            _simulation = null;
            _playback = null;
            // Own all generated objects. Re-entering Play with domain reload disabled is safe.
            if (_ui != null) { _ui.SetActive(false); Destroy(_ui); }
            if (_world != null) { _world.SetActive(false); Destroy(_world); }
            if (_panel != null) Destroy(_panel);
            foreach (var material in _materials) if (material != null) Destroy(material);
            _materials.Clear();
            _rotors.Clear(); _pistons.Clear(); _sliders.Clear(); _valves.Clear(); _combustors.Clear(); _clutchMaterials.Clear(); _thermalMaterials.Clear(); _inputFields.Clear(); _inputValues.Clear();
            _valueIndices.Clear(); _outputLabels.Clear();
            _plot = null;
        }

        private ulong FirstOutput(string quantity)
        {
            foreach (var channel in _asset.Model.Channels)
                if (!channel.IsInput && channel.Quantity == quantity) return channel.Id;
            return 0;
        }

        private static double Meters(Quantity quantity) => quantity.Unit == Unit.Millimeter ? quantity.Value / 1000 : quantity.Value;

        public void ResetSimulation()
        {
            _playback = null;
            _simulation = _asset.Model.CreateSimulation();
            _snapshot = _simulation.ReadSnapshot(_values);
            _inputValues.Clear();
            foreach (var component in _asset.Components)
                if (component.InputChannel != 0) _inputValues.Add(component.InputChannel, component.InitialInput.Value);
            _running = true;
            _displayEvent = 0;
            _outcome = "";
            _nextTelemetryTime = 0;
            _plot.ClearHistory();
            PlotSnapshot();
            RefreshInterface();
            RefreshWorld();
        }

        public void RunReferenceExperiment()
        {
            ResetSimulation();
            _playback = _asset.CreatePlayback();
            _simulation = null;
            ReadCurrentSnapshot();
            PlotSnapshot();
            RefreshInterface();
        }

        public void SetRunning(bool running)
        {
            _running = running;
            if (_pauseButton != null) _pauseButton.text = running ? "Pause" : "Resume";
        }

        public void AdvanceOnePresentationStep()
        {
            if (_simulation == null && _playback == null) return;
            if (_playback != null && _playback.Completed)
            {
                SetRunning(false);
                return;
            }
            ulong step = _asset.Model.StepNanoseconds;
            ulong delta = Math.Min(MaxPresentationTicks, Math.Max(1UL, PresentationStepNanoseconds / step)) * step;
            if (_playback != null)
            {
                // Short experiments would otherwise show only their initial and final points.
                // Each presentation update still commits at most one bounded atomic batch.
                if (_asset.DurationNanoseconds <= delta) delta = Math.Min(delta, _asset.SampleEveryNanoseconds);
                delta = Math.Min(delta, _asset.DurationNanoseconds - _snapshot.TimeNanoseconds);
            }
            var status = _playback != null ? _playback.Advance(delta) : _simulation.Step(delta);
            if (status != SimulationStatus.Ok)
            {
                SetRunning(false);
                _outcome = "STOPPED / " + status;
                RefreshInterface();
                Debug.LogError("Power simulation stopped: " + status, this);
                return;
            }
            ReadCurrentSnapshot();
            PlotSnapshot();
            if (_playback != null && _playback.Completed)
            {
                SetRunning(false);
                int passed = 0;
                foreach (var check in _asset.Checks)
                {
                    double value = Value(check.ObjectId, check.Field);
                    if (value >= (check.Min ?? double.NegativeInfinity) && value <= (check.Max ?? double.PositiveInfinity) &&
                        Math.Abs(value) <= (check.AbsMax ?? double.PositiveInfinity)) ++passed;
                }
                _outcome = _asset.Checks.Count == 0 ? "COMPLETED / NO KPI CHECKS" :
                    (passed == _asset.Checks.Count ? "PASS / " : "FAIL / ") + passed + " OF " + _asset.Checks.Count + " CHECKS";
                RefreshInterface();
            }
        }

        private void ReadCurrentSnapshot()
        {
            _snapshot = _playback != null ? _playback.ReadSnapshot(_values) : _simulation.ReadSnapshot(_values);
            if (_playback == null) return;
            while (_displayEvent < _asset.Inputs.Count && _asset.Inputs[_displayEvent].TimeNanoseconds <= _snapshot.TimeNanoseconds)
            {
                var input = _asset.Inputs[_displayEvent++];
                _inputValues[input.Channel] = input.Value;
            }
        }

        private void PlotSnapshot() => _plot.Push(_snapshot.TimeNanoseconds, _values);

        private static string Elapsed(ulong nanoseconds)
        {
            if (nanoseconds == 0) return "0 s";
            if (nanoseconds < 1000) return nanoseconds + " ns";
            if (nanoseconds < 1_000_000) return (nanoseconds / 1e3).ToString("G5", CultureInfo.InvariantCulture) + " µs";
            if (nanoseconds < 1_000_000_000) return (nanoseconds / 1e6).ToString("G5", CultureInfo.InvariantCulture) + " ms";
            return (nanoseconds / 1e9).ToString("G6", CultureInfo.InvariantCulture) + " s";
        }

        private static string PlotUnit(Unit unit) => unit switch
        {
            Unit.RadianPerSecond => "rpm", Unit.Second => "s", Unit.Kelvin => "K", Unit.Pascal => "Pa",
            Unit.Volt => "V", Unit.Ampere => "A", Unit.Watt => "W", Unit.Joule => "J",
            Unit.Kilogram => "kg", Unit.KilogramPerSecond => "kg/s", Unit.NewtonMeter => "N·m",
            Unit.MeterPerSecond => "m/s", Unit.Meter => "m", Unit.Radian => "rad", Unit.Newton => "N",
            Unit.CubicMeter => "m³", Unit.CubicMeterPerSecond => "m³/s", Unit.JoulePerKelvin => "J/K",
            Unit.KilogramPerCubicMeter => "kg/m³", Unit.JoulePerKilogram => "J/kg",
            Unit.NewtonSecond => "N·s", Unit.Coulomb => "C", Unit.Fraction => "fraction",
            Unit.StateCode => "state", _ => unit.ToString()
        };

        private static string PlotValue(double value, Unit unit)
        {
            if (unit == Unit.RadianPerSecond) value *= 30 / Math.PI;
            return value.ToString("G5", CultureInfo.InvariantCulture);
        }

        private void RefreshPlotLabels()
        {
            if (_plot.SampleCount == 0) return;
            Unit unit = _primary.Unit;
            string suffix = " " + PlotUnit(unit);
            _primaryLabel.text = PlotValue(Output(_primary.Id), unit) + suffix;
            _comparisonLabel.text = _comparison.Id == 0 ? "—" : PlotValue(Output(_comparison.Id), unit) + suffix;
            _plot.Range(out double low, out double high);
            _plotRange.text = PlotValue(low, unit) + " … " + PlotValue(high, unit) + suffix +
                "   /   " + _plot.SampleCount + " samples   /   " + Elapsed(_plot.SpanNanoseconds);
        }

        private void BuildPlot(VisualElement telemetry)
        {
            var outputs = _asset.Model.Channels.Where(c => !c.IsInput).ToArray();
            var row = Box(telemetry, "plot-controls");
            _plot = new TelemetryPlot(_values.Length);
            string Caption(ChannelInfo c) => c.ObjectId + " / " + c.Quantity.Replace('_', ' ') + " (" + PlotUnit(c.Unit) + ")";
            var primary = new DropdownField { name = "plot-primary", choices = outputs.Select(Caption).ToList() };
            var comparison = new DropdownField { name = "plot-comparison" };
            Text(row, "A", "mint");
            row.Add(primary);
            Text(row, "B", "blue");
            row.Add(comparison);
            _plotRange = Text(row, "", "hint");
            telemetry.Add(_plot);

            var compatible = new List<ChannelInfo>();
            void ShowSelection()
            {
                _plot.SelectColumns(_valueIndices[_primary.Id], _comparison.Id == 0 ? -1 : _valueIndices[_comparison.Id]);
                primary.tooltip = Caption(_primary);
                comparison.tooltip = _comparison.Id == 0 ? "Compare another output with the same unit" : Caption(_comparison);
                RefreshPlotLabels();
            }
            void ChoosePrimary(int index, bool initial)
            {
                _primary = outputs[index];
                compatible.Clear();
                compatible.AddRange(outputs.Where(c => c.Unit == _primary.Unit && c.Id != _primary.Id));
                var choices = new List<string> { "No comparison" };
                choices.AddRange(compatible.Select(Caption));
                comparison.choices = choices;
                int previous = compatible.FindIndex(c => c.Id == _comparison.Id);
                int selected = initial && compatible.Count > 0 ? 1 : previous + 1;
                _comparison = selected == 0 ? default : compatible[selected - 1];
                comparison.SetValueWithoutNotify(choices[selected]);
                comparison.SetEnabled(compatible.Count != 0);
                ShowSelection();
            }

            int first = Array.FindIndex(outputs, c => c.Id == Channels.Output(c.ObjectId, Field.MeanResidenceTime));
            if (first < 0) first = Array.FindIndex(outputs, c => c.Quantity == "speed");
            if (first < 0) first = Array.FindIndex(outputs, c => c.Unit == Unit.Kelvin);
            if (first < 0) first = 0;
            _comparison = default;
            primary.SetValueWithoutNotify(primary.choices[first]);
            ChoosePrimary(first, true);
            primary.RegisterValueChangedCallback(evt =>
            {
                int index = primary.choices.IndexOf(evt.newValue);
                if (index >= 0) ChoosePrimary(index, false);
            });
            comparison.RegisterValueChangedCallback(evt =>
            {
                int index = comparison.choices.IndexOf(evt.newValue);
                if (index < 0) return;
                _comparison = index == 0 ? default : compatible[index - 1];
                ShowSelection();
            });
        }

        private void ChangeInput(ulong channel, string text)
        {
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
            {
                _outcome = "INVALID INPUT / EXPECTED A NUMBER";
                RefreshInterface();
                return;
            }
            var simulation = _playback != null ? _playback.ForkSimulation() : _simulation;
            var status = simulation.SubmitInputs(new[] { new Scalar(channel, value) });
            if (status == SimulationStatus.Ok)
            {
                _simulation = simulation; _playback = null;
                _inputValues[channel] = value; _outcome = "";
                ReadCurrentSnapshot();
                PlotSnapshot();
            }
            else _outcome = "INPUT REJECTED / " + status;
            RefreshInterface();
        }

        private void FixedUpdate()
        {
            if (_running) AdvanceOnePresentationStep();
        }

        private void Update()
        {
            if (_simulation == null && _playback == null) return;
            RefreshWorld();
            if (Time.unscaledTimeAsDouble >= _nextTelemetryTime)
            {
                RefreshInterface();
                _nextTelemetryTime = Time.unscaledTimeAsDouble + 0.1;
            }
        }

        private double Value(uint id, Field field) => Output(Channels.Output(id, field));
        private double Output(ulong channel) => channel == 0 ? 0 : _values[_valueIndices[channel]].Value;

        private void RefreshInterface()
        {
            _timeLabel.text = Elapsed(_snapshot.TimeNanoseconds);
            RefreshPlotLabels();
            _currentLabel.text = _firstCurrent == 0 ? "—" : Output(_firstCurrent).ToString("F2") + " A";
            _temperatureLabel.text = _firstTemperature == 0 ? "—" : (Output(_firstTemperature) - 273.15).ToString("F2") + " °C";
            _balanceLabel.text = Value(0, Field.EnergyResidual).ToString("E2") + " J";
            foreach (var field in _inputFields)
            {
                var focused = field.Value.panel == null ? null : field.Value.panel.focusController.focusedElement as VisualElement;
                if (focused == field.Value || (focused != null && field.Value.Contains(focused))) continue;
                field.Value.SetValueWithoutNotify(_inputValues[field.Key].ToString("G17", CultureInfo.InvariantCulture));
            }
            foreach (var label in _outputLabels) label.Value.text = Output(label.Key).ToString("G6", CultureInfo.InvariantCulture);
            foreach (uint clutch in _clutchMaterials.Keys)
                if (_outputLabels.TryGetValue(Channels.Output(clutch, Field.ClutchMode), out var label))
                    label.text = ((ClutchMode)(int)Value(clutch, Field.ClutchMode)).ToString();
            _pauseButton.text = _running ? "Pause" : "Resume";
            _stateLabel.text = _outcome.Length > 0 ? _outcome : (_playback != null ? "SAVED EXPERIMENT" : "INTERACTIVE LAB") + "  /  " + (_running ? "RUNNING" : "PAUSED");
        }

        private void RefreshWorld()
        {
            // Reduce in double before converting to Unity's float transforms.
            foreach (var rotor in _rotors)
                rotor.Value.localRotation = Quaternion.Euler((float)(Value(rotor.Key, Field.Angle) % (2 * Math.PI) * Mathf.Rad2Deg), 0, 0);
            foreach (var piston in _pistons)
                piston.Value.Piston.localPosition = piston.Value.Top - Vector3.up *
                    (float)(Value(piston.Key, Field.PistonDisplacement) / piston.Value.StrokeMeters);
            foreach (var slider in _sliders)
                slider.Value.Piston.localPosition = slider.Value.Top + Vector3.up *
                    (float)((Value(slider.Key, Field.Displacement) - slider.Value.MinimumMeters) / slider.Value.StrokeMeters);
            foreach (var valve in _valves)
                valve.Value.Stem.localPosition = valve.Value.Closed + Vector3.up * (float)(0.4 * Value(valve.Key, Field.Opening));
            foreach (var clutch in _clutchMaterials)
            {
                var mode = (ClutchMode)(int)Value(clutch.Key, Field.ClutchMode);
                Color color = mode == ClutchMode.Disengaged ? new Color(0.25f, 0.3f, 0.35f)
                    : mode == ClutchMode.Locked ? new Color(0.15f, 0.75f, 0.35f) : new Color(1, 0.55f, 0.1f);
                clutch.Value.SetColor("_BaseColor", color);
            }
            foreach (var combustor in _combustors)
            {
                var visual = combustor.Value;
                double heat = Value(combustor.Key, Field.HeatReleased);
                if (_snapshot.TimeNanoseconds != visual.PreviousTime || _snapshot.TimeNanoseconds == 0)
                {
                    double watts = _snapshot.TimeNanoseconds > visual.PreviousTime
                        ? (heat - visual.PreviousHeat) / ((_snapshot.TimeNanoseconds - visual.PreviousTime) * 1e-9) : 0;
                    visual.Surface.SetColor("_BaseColor", Color.Lerp(new Color(0.2f, 0.25f, 0.3f), new Color(1, 0.4f, 0.05f), Mathf.Clamp01((float)(watts / 20000))));
                    visual.PreviousHeat = heat; visual.PreviousTime = _snapshot.TimeNanoseconds;
                }
            }
            foreach (var heat in _thermalMaterials)
                heat.Value.SetColor("_BaseColor", Color.Lerp(new Color(0.12f, 0.40f, 0.46f), new Color(1, 0.35f, 0.12f),
                    Mathf.Clamp01((float)(Value(heat.Key, Field.Temperature) - 290) / 80)));
        }

        private Material Surface(Color color, float metallic = 0.35f)
        {
            var template = Resources.Load<Material>("PowerLit");
            if (template == null) throw new InvalidOperationException("Missing PowerLit material. Run Power > Prepare project in the Unity Editor.");
            var material = new Material(template);
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", 0.6f);
            _materials.Add(material);
            return material;
        }

        private GameObject Shape(string objectName, PrimitiveType type, Vector3 position, Vector3 scale, Material surface, Transform parent = null)
        {
            var item = GameObject.CreatePrimitive(type);
            item.name = objectName;
            item.transform.SetParent(parent == null ? _world.transform : parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = scale;
            item.GetComponent<Renderer>().sharedMaterial = surface;
            var collider = item.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            return item;
        }

        private Transform Rotor(string rotorName, Vector3 position, float radius, Material surface, Material bright)
        {
            var pivot = new GameObject(rotorName).transform;
            pivot.SetParent(_world.transform, false);
            pivot.localPosition = position;
            var disc = Shape("Flywheel", PrimitiveType.Cylinder, Vector3.zero, new Vector3(radius * 2, 0.20f, radius * 2), surface, pivot);
            disc.transform.localRotation = Quaternion.Euler(0, 0, 90);
            for (int i = 0; i < 8; ++i)
            {
                float angle = i * Mathf.PI / 4;
                var spoke = Shape("Rotor marker", PrimitiveType.Cube,
                    new Vector3(0.23f, radius * 0.64f * Mathf.Cos(angle), radius * 0.64f * Mathf.Sin(angle)),
                    new Vector3(0.06f, radius * 0.48f, 0.06f), bright, pivot);
                spoke.transform.localRotation = Quaternion.Euler(i * 45, 0, 0);
            }
            return pivot;
        }

        private void BuildWorld()
        {
            _world = new GameObject("Power generated lab");
            _world.transform.SetParent(transform, false);
            var floor = Surface(new Color(0.035f, 0.055f, 0.07f), 0.15f);
            var steel = Surface(new Color(0.26f, 0.33f, 0.37f), 0.8f);
            var mint = Surface(new Color(0.37f, 0.89f, 0.69f));
            var blue = Surface(new Color(0.35f, 0.63f, 0.91f));
            var grid = Surface(new Color(0.065f, 0.10f, 0.12f), 0);
            var copper = Surface(new Color(0.65f, 0.36f, 0.18f));
            Shape("Lab deck", PrimitiveType.Cube, new Vector3(0, -0.2f, 0), new Vector3(40, 0.3f, 40), floor);
            for (int i = -10; i <= 10; ++i)
            {
                Shape("Grid X", PrimitiveType.Cube, new Vector3(i, -0.04f, 0), new Vector3(0.012f, 0.006f, 20), grid);
                Shape("Grid Z", PrimitiveType.Cube, new Vector3(0, -0.04f, i), new Vector3(20, 0.006f, 0.012f), grid);
            }
            var positions = new Dictionary<uint, Vector3>();
            // Passage cells belong between their two vessels, in authored flow order.
            var cells = new HashSet<uint>();
            foreach (var component in _asset.Components)
                if (component.FuelDuct != null) cells.UnionWith(component.FuelDuct.Cells);
            var visibleNodes = _asset.Nodes.Where(node => !cells.Contains(node.Id)).ToArray();
            int columns = Math.Min(4, Math.Max(1, (int)Math.Ceiling(Math.Sqrt(visibleNodes.Length))));
            int rows = (visibleNodes.Length + columns - 1) / columns;
            for (int i = 0; i < visibleNodes.Length; ++i)
            {
                var node = visibleNodes[i];
                var position = new Vector3((i % columns - (columns - 1) * 0.5f) * 3.2f, 1.6f, (i / columns - (rows - 1) * 0.5f) * 2.8f);
                if (node.Domain == Domain.Rotational)
                {
                    var surface = Surface(i % 2 == 0 ? new Color(0.12f, 0.40f, 0.36f) : new Color(0.16f, 0.30f, 0.46f));
                    _rotors.Add(node.Id, Rotor("Rotor " + node.Id, position, 0.75f, surface, i % 2 == 0 ? mint : blue));
                    Shape("Mount " + node.Id, PrimitiveType.Cube, new Vector3(position.x, 0.3f, position.z), new Vector3(1.6f, 0.6f, 1.5f), surface);
                    Shape("Bearing " + node.Id, PrimitiveType.Cube, new Vector3(position.x - 0.35f, 1, position.z), new Vector3(0.2f, 1.1f, 0.3f), steel);
                }
                else if (node.Domain == Domain.Translational)
                {
                    var owner = _asset.Components.FirstOrDefault(c => c.Kind == ComponentKind.HydraulicPiston && c.NodeA == node.Id);
                    var stop = _asset.Components.FirstOrDefault(c => c.Kind == ComponentKind.TravelStop && c.NodeA == node.Id);
                    double minimum = owner != null ? Meters(owner.HydraulicPiston.MinimumPosition) : stop != null ? Meters(stop.TravelStop.MinimumPosition) : 0;
                    double stroke = owner != null ? Meters(owner.HydraulicPiston.MaximumPosition) - minimum : stop != null ? Meters(stop.TravelStop.MaximumPosition) - minimum : .1;
                    var slider = Shape("Slider " + node.Id, PrimitiveType.Cube, position, new Vector3(0.7f, 0.2f, 0.7f), copper);
                    _sliders.Add(node.Id, new PistonVisual { Piston = slider.transform, Top = position, MinimumMeters = minimum, StrokeMeters = stroke });
                    Shape("Slider guide " + node.Id, PrimitiveType.Cube, position + new Vector3(-0.5f, 0.5f, 0), new Vector3(0.08f, 1.5f, 0.7f), steel);
                }
                else if (node.Domain == Domain.Battery)
                {
                    position.y = 0.9f;
                    Shape("Battery " + node.Id, PrimitiveType.Cube, position, new Vector3(1.3f, 0.9f, 0.9f), steel);
                    Shape("Battery positive terminal " + node.Id, PrimitiveType.Cylinder, position + new Vector3(-0.4f, 0.6f, 0), new Vector3(0.15f, 0.12f, 0.15f), copper);
                    Shape("Battery negative terminal " + node.Id, PrimitiveType.Cylinder, position + new Vector3(0.4f, 0.6f, 0), new Vector3(0.15f, 0.12f, 0.15f), blue);
                }
                else if (node.Domain == Domain.Hydraulic)
                {
                    position.y = 1.0f;
                    Shape("Hydraulic chamber " + node.Id, PrimitiveType.Cylinder, position, new Vector3(1.0f, 0.65f, 1.0f), blue);
                    Shape("Hydraulic compliance marker " + node.Id, PrimitiveType.Cube, position + Vector3.up * 0.7f, new Vector3(0.7f, 0.08f, 0.7f), steel);
                }
                else if (node.Domain == Domain.Fuel || node.Domain == Domain.CompressibleFuel || node.Domain == Domain.RelaxingFuel)
                {
                    position.y = 1.0f;
                    var surface = Surface(new Color(0.15f, 0.48f, 0.35f));
                    _thermalMaterials.Add(node.Id, surface);
                    Shape("Fuel vessel " + node.Id, PrimitiveType.Cylinder, position, new Vector3(1.3f, 0.8f, 1.3f), surface);
                    Shape("Fuel vessel lid " + node.Id, PrimitiveType.Cylinder, position + Vector3.up * 0.85f, new Vector3(1.4f, 0.05f, 1.4f), steel);
                }
                else if (node.Domain == Domain.Gas)
                {
                    position.y = 1.0f;
                    var surface = Surface(new Color(0.12f, 0.40f, 0.46f));
                    _thermalMaterials.Add(node.Id, surface);
                    Shape("Gas volume " + node.Id, PrimitiveType.Cylinder, position, new Vector3(1.4f, 0.8f, 1.4f), surface);
                    Shape("Gas lid " + node.Id, PrimitiveType.Cylinder, position + Vector3.up * 0.85f, new Vector3(1.5f, 0.05f, 1.5f), steel);
                }
                else
                {
                    position.y = 0.7f;
                    var surface = Surface(new Color(0.12f, 0.40f, 0.46f));
                    _thermalMaterials.Add(node.Id, surface);
                    Shape("Thermal node " + node.Id, PrimitiveType.Cube, position, new Vector3(1.4f, 1.2f, 1.2f), surface);
                    for (int fin = 0; fin < 5; ++fin)
                        Shape("Heat fin", PrimitiveType.Cube, position + new Vector3(-0.56f + fin * 0.28f, 0.72f, 0), new Vector3(0.06f, 0.4f, 1.2f), steel);
                }
                positions.Add(node.Id, position);
            }
            var cylinderCounts = new Dictionary<uint, int>();
            foreach (var component in _asset.Components)
            {
                Vector3 a = positions[component.NodeA];
                if (component.Kind == ComponentKind.SealedCylinder || component.Kind == ComponentKind.GasCylinder)
                {
                    cylinderCounts.TryGetValue(component.NodeA, out int ordinal);
                    cylinderCounts[component.NodeA] = ordinal + 1;
                    // Schematic travel is normalized to one scene unit; the physics channels remain SI.
                    Vector3 top = a + new Vector3(0, 1.8f, ordinal * 0.85f);
                    Shape("Cylinder head " + component.Id, PrimitiveType.Cube, top + Vector3.up * 0.25f, new Vector3(0.8f, 0.15f, 0.7f), steel);
                    for (int side = -1; side <= 1; side += 2)
                        Shape("Cylinder wall " + component.Id, PrimitiveType.Cube, top + new Vector3(side * 0.42f, -0.5f, 0), new Vector3(0.06f, 1.3f, 0.7f), steel);
                    var piston = Shape("Piston " + component.Id, PrimitiveType.Cube, top, new Vector3(0.7f, 0.15f, 0.6f), copper);
                    Quantity stroke = component.Kind == ComponentKind.GasCylinder ? component.MovingCylinder.Stroke : component.Cylinder.Stroke;
                    _pistons.Add(component.Id, new PistonVisual { Piston = piston.transform, Top = top,
                        StrokeMeters = stroke.Unit == Unit.Millimeter ? stroke.Value / 1000 : stroke.Value });
                    Connection("Crank connection " + component.Id, a, top - Vector3.up * 1.2f, steel, 0.08f);
                    if (component.Kind == ComponentKind.GasCylinder)
                        Connection("Cylinder chamber " + component.Id, top, positions[component.NodeB], blue, 0.1f);
                }
                if (component.Kind == ComponentKind.Shaft || component.Kind == ComponentKind.ThermalLink)
                    Connection("Component " + component.Id, a, component.NodeB == 0 ? new Vector3(a.x, 0.05f, a.z + 1) : positions[component.NodeB],
                        component.Kind == ComponentKind.Shaft ? steel : copper, component.Kind == ComponentKind.Shaft ? 0.15f : 0.07f);
                if (component.Kind == ComponentKind.FuelRestriction || component.Kind == ComponentKind.FuelCheckValve || component.Kind == ComponentKind.FuelHeatLink)
                    Connection((component.Kind == ComponentKind.FuelHeatLink ? "Fuel heat link " : "Fuel restriction ") + component.Id,
                        a, positions[component.NodeB], component.Kind == ComponentKind.FuelHeatLink ? copper : blue, 0.08f);
                if (component.FuelDuct != null)
                {
                    var duct = component.FuelDuct;
                    Vector3 b = positions[component.NodeB];
                    Vector3 inset = (b - a).normalized * .64f;
                    Vector3 start = a + inset, end = b - inset;
                    double Area(Quantity q) => q.Unit == Unit.SquareMillimeter ? q.Value / 1e6 : q.Value;
                    double maximum = duct.FaceAreas == null ? 1 : duct.FaceAreas.Max(Area);
                    for (int cell = 0; cell < duct.Cells.Count; ++cell)
                    {
                        uint id = duct.Cells[cell];
                        double ratio = duct.FaceAreas == null ? 1 :
                            .5 * (Area(duct.FaceAreas[cell]) + Area(duct.FaceAreas[cell + 1])) / maximum;
                        var surface = Surface(new Color(0.15f, 0.48f, 0.35f));
                        _thermalMaterials.Add(id, surface);
                        // Equal schematic lengths, diameter proportional to the square root of area.
                        Connection("Fuel cell " + id, Vector3.Lerp(start, end, (float)cell / duct.Cells.Count),
                            Vector3.Lerp(start, end, (float)(cell + 1) / duct.Cells.Count), surface, .75f * (float)Math.Sqrt(ratio));
                    }
                }
                if (component.Kind == ComponentKind.CompressibleFuelNozzle)
                    Connection("Fuel nozzle " + component.Id, a, positions[component.NodeB], blue, .14f);
                if (component.Kind == ComponentKind.FuelChamber || component.Kind == ComponentKind.CompressibleFuelChamber)
                {
                    Vector3 fuel = positions[component.NodeB], center = (a + fuel) * 0.5f + Vector3.up * 0.6f;
                    Shape("Fuel chamber " + component.Id, PrimitiveType.Cylinder, center, new Vector3(0.7f, 0.4f, 0.7f), copper);
                    Connection("Fuel chamber shaft " + component.Id, a, center, steel, 0.1f);
                    Connection("Fuel chamber port " + component.Id, center, fuel, blue, 0.08f);
                }
                if (component.Kind == ComponentKind.GasOrifice)
                {
                    Vector3 b = component.NodeB == 0 ? a + new Vector3(0, 0, 1.5f) : positions[component.NodeB];
                    if (component.NodeB == 0)
                        Shape("Reservoir " + component.Id, PrimitiveType.Sphere, b, Vector3.one * 0.55f, blue);
                    Connection("Gas restriction " + component.Id, a, b, blue, 0.1f);
                    if (component.ValveTiming != null)
                    {
                        Vector3 closed = (a + b) * 0.5f + Vector3.up * 0.12f;
                        var stem = Shape("Timed valve " + component.Id, PrimitiveType.Cube, closed, new Vector3(0.3f, 0.25f, 0.12f), steel);
                        _valves.Add(component.Id, new ValveVisual { Stem = stem.transform, Closed = closed });
                    }
                }
                if (component.Kind == ComponentKind.HydraulicResistance || component.Kind == ComponentKind.HydraulicOrifice || component.Kind == ComponentKind.HydraulicRelief || component.Kind == ComponentKind.HydraulicSpoolValve)
                {
                    Vector3 b = component.NodeB == 0 ? a + new Vector3(0.8f, 0, 1.3f) : positions[component.NodeB];
                    if (component.NodeB == 0) Shape("Hydraulic reservoir " + component.Id, PrimitiveType.Cube, b, Vector3.one * 0.45f, blue);
                    Connection("Hydraulic valve " + component.Id, a, b, blue, 0.08f);
                    if (component.Kind == ComponentKind.HydraulicSpoolValve)
                    {
                        var owner = _asset.Components.First(c => c.Id == component.SpoolValve.PistonComponent);
                        Vector3 closed = (a + b) * 0.5f + Vector3.up * 0.3f;
                        var stem = Shape("Spool valve " + component.Id, PrimitiveType.Cube, closed, new Vector3(0.3f, 0.25f, 0.2f), steel);
                        _valves.Add(component.Id, new ValveVisual { Stem = stem.transform, Closed = closed });
                        Connection("Spool actuator " + component.Id, positions[owner.NodeA], closed, copper, 0.05f);
                    }
                }
                if (component.Kind == ComponentKind.HydraulicPump)
                {
                    Vector3 outlet = positions[component.NodeB], center = (a + outlet) * 0.5f + Vector3.up * 0.5f;
                    uint inletId = component.HydraulicPump.InletNode;
                    Vector3 inlet = inletId == 0 ? center + new Vector3(0.8f, 0, 1.3f) : positions[inletId];
                    Shape("Hydraulic pump " + component.Id, PrimitiveType.Cylinder, center, new Vector3(0.65f, 0.25f, 0.65f), copper);
                    if (inletId == 0) Shape("Pump reservoir " + component.Id, PrimitiveType.Cube, inlet, Vector3.one * 0.45f, blue);
                    Connection("Pump shaft " + component.Id, a, center, steel, 0.12f);
                    Connection("Pump outlet " + component.Id, center, outlet, blue, 0.08f);
                    Connection("Pump inlet " + component.Id, inlet, center, blue, 0.08f);
                }
                if (component.Kind is ComponentKind.BatteryMotor or ComponentKind.ResistiveLoad)
                {
                    Vector3 battery = positions[component.Kind == ComponentKind.BatteryMotor ? component.NodeB : component.NodeA];
                    Vector3 consumer = component.Kind == ComponentKind.BatteryMotor ? a : a + Vector3.right * 0.8f;
                    Connection("Electrical supply " + component.Id, battery + Vector3.up * 0.6f, consumer, copper, 0.05f);
                    if (component.Kind == ComponentKind.ResistiveLoad) Shape("Electrical load " + component.Id, PrimitiveType.Cube, consumer, Vector3.one * 0.4f, copper);
                }
                if (component.Kind is ComponentKind.PressureController or ComponentKind.PressureDutyController)
                {
                    ulong target = component.Kind == ComponentKind.PressureController ? component.PressureController.TargetChannel : component.PressureDutyController.TargetChannel;
                    var motor = _asset.Components.Single(c => (c.Kind is ComponentKind.DcMotor or ComponentKind.BatteryMotor) && c.InputChannel == target);
                    Vector3 center = a + new Vector3(0, 1.8f, 1.3f);
                    Shape("Pressure regulator " + component.Id, PrimitiveType.Cube, center, new Vector3(0.7f, 0.4f, 0.6f), copper);
                    Connection("Pressure sensor " + component.Id, a, center, blue, 0.05f);
                    Connection((component.Kind == ComponentKind.PressureController ? "Voltage command " : "Duty command ") + component.Id, center, positions[motor.NodeA], copper, 0.05f);
                }
                if (component.Kind == ComponentKind.GasHeatLink)
                    Connection("Gas wall link " + component.Id, a, positions[component.NodeB], copper, 0.07f);
                if (component.Kind == ComponentKind.TorqueConverter)
                {
                    Vector3 b = positions[component.NodeB];
                    Vector3 center = (a + b) * 0.5f + Vector3.up * 0.8f;
                    Shape("Converter pump " + component.Id, PrimitiveType.Sphere, center - Vector3.right * 0.2f, new Vector3(0.3f, 0.8f, 0.8f), copper);
                    Shape("Converter turbine " + component.Id, PrimitiveType.Sphere, center + Vector3.right * 0.2f, new Vector3(0.3f, 0.8f, 0.8f), blue);
                    Connection("Converter pump port " + component.Id, a, center - Vector3.right * 0.2f, copper, 0.08f);
                    Connection("Converter turbine port " + component.Id, center + Vector3.right * 0.2f, b, blue, 0.08f);
                    Connection("Converter stationary stator " + component.Id, center, new Vector3(center.x, 0.05f, center.z), steel, 0.06f);
                }
                if (component.Kind == ComponentKind.IdealGear)
                {
                    Vector3 b = positions[component.NodeB];
                    Vector3 center = (a + b) * 0.5f + Vector3.up * 0.4f;
                    Shape("Ideal gear " + component.Id, PrimitiveType.Cylinder, center, new Vector3(0.8f, 0.1f, 0.8f), steel);
                    Connection("Gear port A " + component.Id, a, center, copper, 0.08f);
                    Connection("Gear port B " + component.Id, center, b, steel, 0.08f);
                }
                if ((component.Kind == ComponentKind.PlanetaryGear || component.Kind == ComponentKind.DoublePinionPlanetaryGear || component.Kind == ComponentKind.CarrierGear))
                {
                    Vector3 ring = positions[component.NodeB], carrier = positions[component.NodeC];
                    Vector3 center = (a + ring + carrier) / 3 + Vector3.up * 0.65f;
                    // Schematic members identify the three ports; these are not tooth geometry.
                    string gearName = component.Kind == ComponentKind.CarrierGear ? "Carrier gear " : "Planetary gear ";
                    Shape(gearName + component.Id, PrimitiveType.Cylinder, center, new Vector3(1.1f, 0.08f, 1.1f), steel);
                    Shape("Planetary carrier marker " + component.Id, PrimitiveType.Cylinder, center + Vector3.up * 0.15f, new Vector3(0.8f, 0.05f, 0.8f), blue);
                    Shape("Planetary sun marker " + component.Id, PrimitiveType.Cylinder, center + Vector3.up * 0.27f, new Vector3(0.35f, 0.08f, 0.35f), copper);
                    Connection((component.Kind == ComponentKind.CarrierGear ? "Carrier mesh port A " : "Planetary sun ") + component.Id, a, center, copper, 0.08f);
                    Connection((component.Kind == ComponentKind.CarrierGear ? "Carrier mesh port B " : "Planetary ring ") + component.Id, ring, center, steel, 0.08f);
                    Connection("Planetary carrier " + component.Id, carrier, center, blue, 0.08f);
                }
                if (component.Kind == ComponentKind.LiquidRailFeed)
                {
                    Shape("Liquid rail feed " + component.Id, PrimitiveType.Cube, a + Vector3.up * 1.1f, new Vector3(0.45f, 0.3f, 0.45f), blue);
                    continue;
                }
                if (component.Kind == ComponentKind.LiquidFuelTank)
                {
                    Vector3 tankCenter = a + Vector3.right * 1.2f + Vector3.up * 0.7f;
                    Shape("Liquid fuel tank " + component.Id, PrimitiveType.Cylinder, tankCenter, new Vector3(0.55f, 0.4f, 0.55f), blue);
                    if (component.LiquidFuelTank != null && component.LiquidFuelTank.Headspace != null && component.LiquidFuelTank.Headspace.PhaseEquilibrium)
                        Connection("Tank phase exchange " + component.Id, tankCenter, positions[component.LiquidFuelTank.Headspace.GasNode], copper, 0.05f);
                    continue;
                }
                if (component.Kind == ComponentKind.LiquidRailReturn)
                {
                    Shape("Liquid rail return " + component.Id, PrimitiveType.Cube, a + Vector3.left * 1.2f + Vector3.up * 0.8f, new Vector3(0.4f, 0.25f, 0.4f), blue);
                    continue;
                }
                if (component.Kind == ComponentKind.HydraulicAtController)
                {
                    Shape("AT feedback controller " + component.Id, PrimitiveType.Cube, a + Vector3.up * 1.4f, new Vector3(0.55f, 0.35f, 0.45f), blue);
                    continue;
                }
                if (component.Kind == ComponentKind.DualClutchController)
                {
                    Shape("DCT sampled controller " + component.Id, PrimitiveType.Cube, a + Vector3.up * 1.4f, new Vector3(0.55f, 0.35f, 0.45f), blue);
                    continue;
                }
                if (component.Kind == ComponentKind.Solenoid)
                {
                    Shape("Needle solenoid " + component.Id, PrimitiveType.Cylinder, a + Vector3.up * 0.3f, new Vector3(0.35f, 0.3f, 0.35f), copper);
                    if (component.HeatNode != 0) Connection("Solenoid heat " + component.Id, a, positions[component.HeatNode], copper, 0.035f);
                    continue;
                }
                if (component.Kind == ComponentKind.TravelStop)
                {
                    Shape("Needle stroke stop " + component.Id, PrimitiveType.Cube, a + Vector3.right * 0.5f, new Vector3(0.12f, 0.5f, 0.5f), steel);
                    continue;
                }
                if (component.Kind == ComponentKind.NeedleDriver)
                {
                    Shape("Needle drive controller " + component.Id, PrimitiveType.Cube, a + Vector3.up * 1.1f, new Vector3(0.4f, 0.3f, 0.4f), blue);
                    continue;
                }
                if (component.Kind == ComponentKind.LiquidFuelInjector)
                {
                    var center = positions[component.NodeA] + new Vector3(-1.4f, 1.2f, 0.5f);
                    Shape("Liquid fuel rail " + component.Id, PrimitiveType.Cylinder, center, new Vector3(0.3f, 0.5f, 0.3f), copper);
                    Connection("Liquid nozzle " + component.Id, center, positions[component.NodeA], copper, 0.045f);
                    continue;
                }
                if (component.Kind == ComponentKind.FuelFilm)
                {
                    Vector3 center=(a+positions[component.NodeB])*0.5f+Vector3.up*0.4f;
                    Shape("Liquid fuel film "+component.Id,PrimitiveType.Cube,center,new Vector3(0.7f,0.08f,0.6f),copper);
                    Connection("Film heat source "+component.Id,positions[component.NodeB],center,copper,0.05f);
                    string exchange = component.FuelFilm != null && component.FuelFilm.PhaseEquilibrium != null ? "Fuel phase exchange " : "Fuel vapor admission ";
                    Connection(exchange+component.Id,center,a,copper,0.06f);
                }
                if (component.Kind == ComponentKind.GasFuelInjector)
                {
                    Vector3 tip = (a + positions[component.NodeB]) * 0.5f + Vector3.up * 0.4f;
                    var needle = Shape("Fuel injector " + component.Id, PrimitiveType.Cube, tip, new Vector3(0.25f, 0.4f, 0.2f), copper);
                    _valves.Add(component.Id, new ValveVisual { Stem = needle.transform, Closed = tip });
                    Connection("Fuel rail " + component.Id, a, tip, copper, 0.06f);
                    Connection("Fuel admission " + component.Id, tip, positions[component.NodeB], copper, 0.06f);
                    Connection("Fuel timing " + component.Id, positions[component.FuelInjector.CrankNode], tip, steel, 0.04f);
                }
                if (component.Kind == ComponentKind.GasPiston)
                {
                    Connection("Gas piston " + component.Id, a, positions[component.NodeB], copper, 0.1f);
                    Shape("Gas separator rod " + component.Id, PrimitiveType.Cylinder, a + Vector3.up * 0.45f,
                        new Vector3(0.12f, 0.4f, 0.12f), steel).transform.SetParent(_sliders[component.NodeA].Piston, true);
                }
                if (component.Kind == ComponentKind.HydraulicPiston)
                {
                    Connection("Piston front chamber " + component.Id, a, positions[component.NodeB], blue, 0.08f);
                    if (component.HydraulicPiston.BackNode != 0)
                        Connection("Piston back chamber " + component.Id, a, positions[component.HydraulicPiston.BackNode], blue, 0.08f);
                    var visual = _sliders[component.NodeA];
                    double clearance = (Meters(component.HydraulicPiston.ContactPosition) - visual.MinimumMeters) / visual.StrokeMeters;
                    Shape("Piston contact pad " + component.Id, PrimitiveType.Cube, a + Vector3.up * (float)clearance,
                        new Vector3(0.9f, 0.08f, 0.9f), mint);
                }
                if (component.Kind == ComponentKind.Clutch || component.Kind == ComponentKind.HydraulicClutch || component.Kind == ComponentKind.PistonClutch)
                {
                    Vector3 b = component.NodeB == 0 ? a + new Vector3(0, 0, 1.5f) : positions[component.NodeB];
                    Vector3 center = (a + b) * 0.5f + Vector3.up * 0.45f;
                    var surface = Surface(new Color(0.25f, 0.3f, 0.35f));
                    var plateA = Shape("Clutch plate A " + component.Id, PrimitiveType.Cylinder, center - Vector3.right * 0.12f, new Vector3(0.7f, 0.04f, 0.7f), surface);
                    var plateB = Shape("Clutch plate B " + component.Id, PrimitiveType.Cylinder, center + Vector3.right * 0.12f, new Vector3(0.7f, 0.04f, 0.7f), surface);
                    plateA.transform.localRotation = Quaternion.Euler(0, 0, 90);
                    plateB.transform.localRotation = Quaternion.Euler(0, 0, 90);
                    Connection("Clutch input " + component.Id, a, center, steel, 0.08f);
                    Connection("Clutch output " + component.Id, center, b, steel, 0.08f);
                    _clutchMaterials.Add(component.Id, surface);
                    if (component.Kind == ComponentKind.HydraulicClutch)
                        Connection("Pressure actuator " + component.Id, positions[component.HydraulicClutch.PressureNode], center, blue, 0.07f);
                    if (component.Kind == ComponentKind.PistonClutch)
                    {
                        var piston = _asset.Components.First(c => c.Id == component.PistonClutch.PistonComponent);
                        Connection("Piston actuator " + component.Id, positions[piston.NodeA], center, copper, 0.07f);
                    }
                }
                if (component.Kind == ComponentKind.PremixedCombustion)
                {
                    var surface = Surface(new Color(0.2f, 0.25f, 0.3f));
                    Shape("Combustion " + component.Id, PrimitiveType.Sphere, positions[component.NodeB] + new Vector3(0.6f, 1.1f, 0), Vector3.one * 0.35f, surface);
                    _combustors.Add(component.Id, new CombustionVisual { Surface = surface });
                }
                if (component.HeatNode != 0) Connection("Loss path " + component.Id, a, positions[component.HeatNode], copper, 0.05f);
            }
            _distance = Math.Max(12, Math.Max(columns * 3.2f, rows * 2.8f) * 1.6f);
            var cameraObject = new GameObject("Lab camera");
            cameraObject.transform.SetParent(_world.transform, false);
            _camera = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = new Color(0.025f, 0.04f, 0.055f);
            _camera.fieldOfView = 38;
            _camera.nearClipPlane = 0.1f;
            _camera.farClipPlane = 100;
            PositionCamera();
            var lightObject = new GameObject("Lab key light");
            lightObject.transform.SetParent(_world.transform, false);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 2.3f;
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(45, -35, 0);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.35f, 0.42f, 0.49f);
        }

        private void Connection(string connectionName, Vector3 a, Vector3 b, Material surface, float width)
        {
            Vector3 direction = b - a;
            var item = Shape(connectionName, PrimitiveType.Cylinder, (a + b) * 0.5f,
                new Vector3(width, direction.magnitude * 0.5f, width), surface);
            item.transform.localRotation = Quaternion.FromToRotation(Vector3.up, direction);
        }

        private void PositionCamera()
        {
            var target = transform.TransformPoint(new Vector3(0, 0.8f, 0));
            _camera.transform.position = target + Quaternion.Euler(_pitch, _yaw, 0) * new Vector3(0, 0, -_distance);
            _camera.transform.LookAt(target);
        }

        private void BuildInterface()
        {
            _panel = ScriptableObject.CreateInstance<PanelSettings>();
            _panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            _panel.referenceResolution = new Vector2Int(1600, 1000);
            _panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            _panel.match = 0.5f;
            _panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("PowerTheme");
            _ui = new GameObject("Power interface");
            _ui.transform.SetParent(transform, false);
            var document = _ui.AddComponent<UIDocument>();
            document.panelSettings = _panel;
            var root = document.rootVisualElement;
            root.styleSheets.Add(Resources.Load<StyleSheet>("PowerStudio"));
            root.AddToClassList("studio");

            var viewport = new VisualElement { name = "viewport" };
            viewport.AddToClassList("viewport");
            root.Add(viewport);
            viewport.RegisterCallback<PointerDownEvent>(e =>
            {
                if (e.button != 0) return;
                _dragPointer = e.pointerId;
                _lastPointer = new Vector2(e.position.x, e.position.y);
                viewport.CapturePointer(e.pointerId);
            });
            viewport.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (_dragPointer != e.pointerId) return;
                var point = new Vector2(e.position.x, e.position.y);
                var delta = point - _lastPointer;
                _lastPointer = point;
                _yaw += delta.x * 0.25f;
                _pitch = Mathf.Clamp(_pitch + delta.y * 0.2f, 8, 75);
                PositionCamera();
            });
            viewport.RegisterCallback<PointerUpEvent>(e =>
            {
                if (_dragPointer != e.pointerId) return;
                _dragPointer = -1;
                viewport.ReleasePointer(e.pointerId);
            });
            viewport.RegisterCallback<PointerCaptureOutEvent>(_ => _dragPointer = -1);
            viewport.RegisterCallback<WheelEvent>(e => { _distance = Mathf.Clamp(_distance + e.delta.y * 0.3f, 7, 60); PositionCamera(); });

            var header = Box(root, "header");
            var brand = Box(header, "brand");
            Text(brand, "POWER!", "wordmark");
            Text(brand, "ENGINEERING STUDIO", "eyebrow");
            _stateLabel = Text(header, "INTERACTIVE LAB", "status");
            _timeLabel = Text(header, "000.00 s", "clock");

            var title = Box(root, "scene-title");
            Text(title, "MODEL LABORATORY", "eyebrow");
            Text(title, _asset.Name, "hero-title");
            Text(title, _asset.Nodes.Count + " nodes · " + _asset.Components.Count + " components · " + _asset.Model.Fidelity, "subtitle");
            Text(title, "Drag to orbit  /  Scroll to zoom", "hint");

            var controls = Box(root, "controls");
            Text(controls, "EXPERIMENT CONTROL", "eyebrow");
            var inputList = new ScrollView(ScrollViewMode.Vertical);
            inputList.AddToClassList("input-list");
            controls.Add(inputList);
            foreach (var channel in _asset.Model.Channels)
            {
                if (!channel.IsInput) continue;
                ulong id = channel.Id;
                var field = new TextField(channel.Quantity + " / " + channel.Id) { isDelayed = true };
                field.tooltip = "Unit: " + channel.Unit + ". Decimal point: '.'; press Enter to apply.";
                field.RegisterValueChangedCallback(e => ChangeInput(id, e.newValue));
                _inputFields.Add(id, field);
                inputList.Add(field);
            }
            if (_inputFields.Count == 0) Text(inputList, "This model has no external inputs.", "hint");
            var actions = Box(controls, "row");
            _pauseButton = AddButton(actions, "Pause", () => SetRunning(!_running));
            AddButton(actions, "Reset", ResetSimulation);
            AddButton(controls, "Run saved experiment", RunReferenceExperiment).AddToClassList("primary-button");
            Text(controls, (_asset.DurationNanoseconds * 1e-9).ToString("G6") + " s · " + _asset.Inputs.Count + " input changes", "hint");
            var outputList = new ScrollView(ScrollViewMode.Vertical);
            outputList.AddToClassList("output-list");
            controls.Add(outputList);
            foreach (var channel in _asset.Model.Channels)
            {
                if (channel.IsInput) continue;
                var row = Box(outputList, "output-row");
                var label = Text(row, channel.ObjectId + " / " + channel.Quantity, "hint");
                label.tooltip = "Channel " + channel.Id + " / " + channel.Unit;
                _outputLabels.Add(channel.Id, Text(row, "—", "output-value"));
            }

            var telemetry = Box(root, "telemetry");
            var metrics = Box(telemetry, "metrics");
            _primaryLabel = Metric(metrics, "CHANNEL A", "—", "mint");
            _comparisonLabel = Metric(metrics, "CHANNEL B", "—", "blue");
            _currentLabel = Metric(metrics, "CURRENT", "0.00 A", "");
            _temperatureLabel = Metric(metrics, "FIRST THERMAL NODE", "—", "");
            _balanceLabel = Metric(metrics, "ENERGY RESIDUAL", "0 J", "");
            BuildPlot(telemetry);
            var footer = Box(root, "footer");
            Text(footer, "Calibration: " + _asset.Model.Calibration + " · model " + _asset.Model.Fingerprint.ToString("x16"), "hint");
            Text(footer, "POWER STUDIO / 0.3", "eyebrow");
        }

        private static VisualElement Box(VisualElement parent, string className)
        {
            var box = new VisualElement(); box.AddToClassList(className); parent.Add(box); return box;
        }
        private static Label Text(VisualElement parent, string text, string className)
        {
            var label = new Label(text); label.AddToClassList(className); parent.Add(label); return label;
        }
        private static Button AddButton(VisualElement parent, string text, Action action)
        {
            var button = new Button(action) { text = text }; parent.Add(button); return button;
        }
        private static Label Metric(VisualElement parent, string title, string value, string color)
        {
            var card = Box(parent, "metric");
            Text(card, title, "eyebrow");
            var label = Text(card, value, "metric-value");
            if (color.Length > 0) label.AddToClassList(color);
            return label;
        }
    }
}
