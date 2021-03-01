using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Mechanics.Kinematics;

namespace Apocalibs.Units.Quantities.Mechanics.Kinematics
{
    public readonly struct Absity : IQuantity<Absity, AbsityMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Absity(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Absity)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        public Absity(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static AbsityMetadata Metadata => QuantityMetadataHelper.GetMetadata<Absity, AbsityMetadata>();
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Absity l)
        {
            return l.Value;
        }

        public static Absity operator -(Absity a, Absity b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Absity(v, u));
        }

        public static double operator ^(Absity l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Absity operator +(Absity a, Absity b)
        {
            return a.Add(b, Metadata, (v, u) => new Absity(v, u));
        }

        public Absity AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Absity(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Absity AsUnit(string unit)
        {
            return this.AsUnit<Absity, AbsityMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Absity(ov, ou, nv, nu));
        }

        public bool Equals(Absity other)
        {
            if (Unit == other.Unit)
            {
                return Value.Equals(other.Value);
            }

            return Value.Equals(other.AsUnit(Unit));
        }

        public int CompareTo(Absity other)
        {
            if (Unit == other.Unit)
            {
                return Value.CompareTo(other.Value);
            }

            return Value.CompareTo(other.AsUnit(Unit));
        }

        public int CompareTo(object obj)
        {
            if (!(obj is Absity other))
            {
                return 1;
            }

            return CompareTo(other);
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