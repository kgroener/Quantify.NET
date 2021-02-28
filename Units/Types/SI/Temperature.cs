using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata.SI;
using System;
using System.Linq;

namespace Apocalibs.Units.Types.SI
{
    public readonly struct Temperature : IValueWithUnit<Temperature, TemperatureMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Temperature(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Temperature)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Temperature()
        {
            Metadata = new TemperatureMetadata();
        }

        public Temperature(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static TemperatureMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Temperature l)
        {
            return l.Value;
        }

        public static Temperature operator -(Temperature a, Temperature b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Temperature(v, u));
        }

        public static double operator ^(Temperature l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Temperature operator +(Temperature a, Temperature b)
        {
            return a.Add(b, Metadata, (v, u) => new Temperature(v, u));
        }

        public Temperature AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Temperature(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Temperature AsUnit(string unit)
        {
            return this.AsUnit<Temperature, TemperatureMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Temperature(ov, ou, nv, nu));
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