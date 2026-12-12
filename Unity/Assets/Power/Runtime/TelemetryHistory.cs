// Copyright (C) 2026 Power! contributors
// Licensed under GPL-3.0-or-later with the Unity Linking Exception.
// See COPYING.NOTICE, LICENSE, and UNITY-LINKING-EXCEPTION.md in the repository root.

using System;
using Power.Core;

namespace Power.Studio
{
    // Bounded presentation samples from one model. A channel change can redraw the
    // completed run without replaying physics, committing inputs or losing the time axis.
    public sealed class TelemetryHistory
    {
        public const int Capacity = 500;
        private readonly ulong[] _times = new ulong[Capacity];
        private readonly double[,] _values;
        private int _head;
        public int Count { get; private set; }
        public int Columns => _values.GetLength(1);

        public TelemetryHistory(int columns)
        {
            if (columns < 1) throw new ArgumentOutOfRangeException(nameof(columns));
            _values = new double[Capacity, columns];
        }

        public void Clear()
        {
            _head = 0;
            Count = 0;
        }

        public void Push(ulong time, Scalar[] values)
        {
            if (values == null || values.Length != Columns) throw new ArgumentException("Expected a complete snapshot.", nameof(values));
            if (Count > 0 && time < TimeAt(Count - 1)) throw new ArgumentOutOfRangeException(nameof(time));
            // Replacing an input frame at this tick must not create a second instant.
            bool replace = Count > 0 && time == TimeAt(Count - 1);
            int slot = replace ? Slot(Count - 1) : _head;
            _times[slot] = time;
            for (int i = 0; i < values.Length; ++i) _values[slot, i] = values[i].Value;
            if (replace) return;
            _head = (_head + 1) % Capacity;
            Count = Math.Min(Count + 1, Capacity);
        }

        private int Slot(int index)
        {
            if (index < 0 || index >= Count) throw new ArgumentOutOfRangeException(nameof(index));
            return (_head - Count + index + Capacity) % Capacity;
        }

        public ulong TimeAt(int index) => _times[Slot(index)];
        public double ValueAt(int index, int column) => _values[Slot(index), column];

        public double TimeFraction(int index)
        {
            ulong first = TimeAt(0), elapsed = TimeAt(index) - first;
            // Subtract integer times before converting. Adjacent ticks can exceed 2^53 ns.
            return Count == 1 ? 0 : (double)elapsed / (TimeAt(Count - 1) - first);
        }

        public void Range(int primary, int secondary, out double minimum, out double maximum)
        {
            minimum = maximum = ValueAt(0, primary);
            for (int i = 0; i < Count; ++i)
            {
                double a = ValueAt(i, primary);
                double b = secondary < 0 ? a : ValueAt(i, secondary);
                minimum = Math.Min(minimum, Math.Min(a, b));
                maximum = Math.Max(maximum, Math.Max(a, b));
            }
        }

        public static double Fraction(double value, double minimum, double maximum)
        {
            if (minimum == maximum) return .5;
            if (double.IsInfinity(maximum - minimum))
                return (value * .5 - minimum * .5) / (maximum * .5 - minimum * .5);
            return (value - minimum) / (maximum - minimum);
        }
    }
}
