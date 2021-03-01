using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Mechanics;

namespace Apocalibs.Units.Quantities.Mechanics
{
    public readonly struct Force : IQuantity<Force, ForceMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Force(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Force)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Force()
        {
            Metadata = new ForceMetadata();
        }

        public Force(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static ForceMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Force l)
        {
            return l.Value;
        }

        public static Force operator -(Force a, Force b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Force(v, u));
        }

        public static double operator ^(Force l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Force operator +(Force a, Force b)
        {
            return a.Add(b, Metadata, (v, u) => new Force(v, u));
        }

        public Force AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Force(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Force AsUnit(string unit)
        {
            return this.AsUnit<Force, ForceMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Force(ov, ou, nv, nu));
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