using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.SI;
using Apocalibs.Units.Quantities.Geometry;
using Apocalibs.Units.Quantities.Mechanics.Kinematics;
using System;
using System.Linq;

namespace Apocalibs.Units.Quantities.SI
{
    public readonly struct Length : IQuantity<Length, LengthMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Length(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Length)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        public Length(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static LengthMetadata Metadata => QuantityMetadataHelper.GetMetadata<Length, LengthMetadata>();
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Length l)
        {
            return l.Value;
        }

        public static Length operator -(Length a, Length b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Length(v, u));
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

        public static Length operator +(Length a, Length b)
        {
            return a.Add(b, Metadata, (v, u) => new Length(v, u));
        }

        public Length AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Length(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Length AsUnit(string unit)
        {
            return this.AsUnit<Length, LengthMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Length(ov, ou, nv, nu));
        }

        public int CompareTo(Length other)
        {
            if (Unit == other.Unit)
            {
                return Value.CompareTo(other.Value);
            }

            return Value.CompareTo(other.AsUnit(Unit));
        }

        public int CompareTo(object obj)
        {
            if (!(obj is Length other))
            {
                return 1;
            }

            return CompareTo(other);
        }

        public bool Equals(Length other)
        {
            if (Unit == other.Unit)
            {
                return Value.Equals(other.Value);
            }

            return Value.AreAlmostEqual(other.AsUnit(Unit));
        }

        public override string ToString()
        {
            return ToString(null, null);
        }

        public string ToString(string format)
        {
            return ToString(format, null);
        }

        public string ToString(IFormatProvider formatProvider)
        {
            return ToString(null, formatProvider);
        }

        public string ToString(string format, IFormatProvider formatProvider)
        {
            return this.ToString(Metadata, format, formatProvider);
        }
    }
}