using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata.SI;
using System;
using System.Linq;

namespace Apocalibs.Units.Types.SI
{
    public readonly struct Mass : IValueWithUnit<Mass, MassMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Mass(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Mass)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Mass()
        {
            Metadata = new MassMetadata();
        }

        public Mass(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static MassMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Mass l)
        {
            return l.Value;
        }

        public static Mass operator -(Mass a, Mass b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Mass(v, u));
        }

        public static double operator ^(Mass l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Mass operator +(Mass a, Mass b)
        {
            return a.Add(b, Metadata, (v, u) => new Mass(v, u));
        }

        public Mass AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Mass(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Mass AsUnit(string unit)
        {
            return this.AsUnit<Mass, MassMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Mass(ov, ou, nv, nu));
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