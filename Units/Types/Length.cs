using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata;

namespace Apocalibs.Units.Types
{
    public readonly struct Length : IValueWithUnit<Length, LengthMetadata>
    {
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;
        private readonly string _baseUnit;

        static Length()
        {
            Metadata = new LengthMetadata();
        }

        public Length(double value, string unit) : this(value, unit, value, unit)
        {
        }

        private Length(double originalValue, string originalUnit, double newValue, string newUnit)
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

        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }
        internal static LengthMetadata Metadata { get; }

        public static implicit operator double(Length l)
        {
            return l.Value;
        }

        public static Length operator -(Length a, Length b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Length(v, u));
        }

        public static Length operator +(Length a, Length b)
        {
            return a.Add(b, Metadata, (v, u) => new Length(v, u));
        }

        public static Area operator *(Length a, Length b)
        {
            return new Area(a.Value * b.AsUnit(a.Unit).Value, $"{a.Unit}^2");
        }

        public static Velocity operator /(Length l, Time t)
        {
            return new Velocity(l.Value / t.Value, $"{l.Unit}.{t.Unit}^-1");
        }

        public static double operator ^(Length l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public Length AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Length(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Length AsUnit(string unit)
        {
            return this.AsUnit<Length, LengthMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Length(ov, ou, nv, nu));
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