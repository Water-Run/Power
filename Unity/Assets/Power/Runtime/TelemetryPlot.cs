// Copyright (C) 2026 Power! contributors
// Licensed under GPL-3.0-or-later with the Unity Linking Exception.
// See COPYING.NOTICE, LICENSE, and UNITY-LINKING-EXCEPTION.md in the repository root.

using System;
using Power.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Power.Studio
{
    public sealed class TelemetryPlot : VisualElement
    {
        private readonly TelemetryHistory _history;
        private int _primary;
        private int _secondary = -1;
        public int SampleCount => _history.Count;
        public ulong SpanNanoseconds => SampleCount < 2 ? 0 : _history.TimeAt(SampleCount - 1) - _history.TimeAt(0);

        public TelemetryPlot(int columns)
        {
            _history = new TelemetryHistory(columns);
            AddToClassList("telemetry-plot");
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        public void SelectColumns(int primary, int secondary)
        {
            if (primary < 0 || primary >= _history.Columns) throw new ArgumentOutOfRangeException(nameof(primary));
            if (secondary < -1 || secondary >= _history.Columns) throw new ArgumentOutOfRangeException(nameof(secondary));
            _primary = primary;
            _secondary = secondary;
            MarkDirtyRepaint();
        }

        public void Push(ulong time, Scalar[] values)
        {
            _history.Push(time, values);
            MarkDirtyRepaint();
        }

        public void ClearHistory()
        {
            _history.Clear();
            MarkDirtyRepaint();
        }

        public void Range(out double minimum, out double maximum) => _history.Range(_primary, _secondary, out minimum, out maximum);

        private void Draw(MeshGenerationContext context)
        {
            if (SampleCount < 2 || contentRect.width < 1 || contentRect.height <= 10) return;
            var painter = context.painter2D;
            float width = contentRect.width;
            float height = contentRect.height;
            Range(out double minimum, out double maximum);
            painter.lineWidth = 1;
            painter.strokeColor = new Color(0.19f, 0.26f, 0.30f);
            for (int i = 1; i < 4; ++i)
            {
                painter.BeginPath();
                painter.MoveTo(new Vector2(0, height * i / 4));
                painter.LineTo(new Vector2(width, height * i / 4));
                painter.Stroke();
            }
            DrawLine(_primary, new Color(0.45f, 0.94f, 0.75f));
            if (_secondary >= 0) DrawLine(_secondary, new Color(0.46f, 0.71f, 1));

            void DrawLine(int column, Color color)
            {
                painter.lineWidth = 2;
                painter.strokeColor = color;
                painter.BeginPath();
                for (int i = 0; i < SampleCount; ++i)
                {
                    double value = _history.ValueAt(i, column);
                    var point = new Vector2(width * (float)_history.TimeFraction(i),
                        height - 5 - (height - 10) * (float)TelemetryHistory.Fraction(value, minimum, maximum));
                    if (i == 0) painter.MoveTo(point); else painter.LineTo(point);
                }
                painter.Stroke();
            }
        }
    }
}
