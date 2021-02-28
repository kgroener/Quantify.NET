using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata.SI;
using System;
using System.Linq;

namespace Apocalibs.Units.Types.SI
{
    public readonly struct Time : IValueWithUnit<Time, TimeMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Time(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Time)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Time()
        {
            Metadata = new TimeMetadata();
        }

        public Time(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static TimeMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Time l)
        {
            return l.Value;
        }

        public static implicit operator TimeSpan(Time t)
        {
            return TimeSpan.FromSeconds(t.AsUnit("s"));
        }

        public static Time operator -(Time a, Time b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Time(v, u));
        }

        public static double operator ^(Time l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Time operator +(Time a, Time b)
        {
            return a.Add(b, Metadata, (v, u) => new Time(v, u));
        }

        public Time AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Time(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Time AsUnit(string unit)
        {
            return this.AsUnit<Time, TimeMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Time(ov, ou, nv, nu));
        }

        public override string ToString()
        {
            return $"{Value} {Unit}";
        }

        public string ToString(string format)
        {
            return $"{Value.ToString(format)} {Unit}";
        }
    }
}