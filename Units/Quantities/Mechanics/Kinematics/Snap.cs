using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Mechanics.Kinematics;

namespace Apocalibs.Units.Quantities.Mechanics.Kinematics
{
    public readonly struct Snap : IQuantity<Snap, SnapMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Snap(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Snap)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        public Snap(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static SnapMetadata Metadata => QuantityMetadataHelper.GetMetadata<Snap, SnapMetadata>();
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Snap l)
        {
            return l.Value;
        }

        public static Snap operator -(Snap a, Snap b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Snap(v, u));
        }

        public static double operator ^(Snap l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Snap operator +(Snap a, Snap b)
        {
            return a.Add(b, Metadata, (v, u) => new Snap(v, u));
        }

        public Snap AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Snap(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Snap AsUnit(string unit)
        {
            return this.AsUnit<Snap, SnapMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Snap(ov, ou, nv, nu));
        }

        public bool Equals(Snap other)
        {
            if (Unit == other.Unit)
            {
                return Value.Equals(other.Value);
            }

            return Value.Equals(other.AsUnit(Unit));
        }

        public int CompareTo(Snap other)
        {
            if (Unit == other.Unit)
            {
                return Value.CompareTo(other.Value);
            }

            return Value.CompareTo(other.AsUnit(Unit));
        }

        public int CompareTo(object obj)
        {
            if (!(obj is Snap other))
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