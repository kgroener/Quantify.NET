using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Geometry;

namespace Apocalibs.Units.Quantities.Geometry
{
    public readonly struct Volume : IQuantity<Volume, VolumeMetadata>
    {
        private static readonly VolumeMetadata Metadata;
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Volume(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Volume)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Volume()
        {
            Metadata = new VolumeMetadata();
        }

        public Volume(double value, string unit) : this(value, unit, value, unit)
        {
        }

        public static string[] Units => Metadata.Units.Keys.ToArray();

        public string Unit { get; }

        public double Value { get; }

        public static implicit operator double(Volume l)
        {
            return l.Value;
        }

        public static Volume operator -(Volume a, Volume b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Volume(v, u));
        }

        public static double operator ^(Volume l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Volume operator +(Volume a, Volume b)
        {
            return a.Add(b, Metadata, (v, u) => new Volume(v, u));
        }

        public Volume AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Volume(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Volume AsUnit(string unit)
        {
            return this.AsUnit<Volume, VolumeMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Volume(ov, ou, nv, nu));
        }

        public bool Equals(Volume other)
        {
            if (Unit == other.Unit)
            {
                return Value.Equals(other.Value);
            }

            return Value.Equals(other.AsUnit(Unit));
        }

        public int CompareTo(Volume other)
        {
            if (Unit == other.Unit)
            {
                return Value.CompareTo(other.Value);
            }

            return Value.CompareTo(other.AsUnit(Unit));
        }

        public int CompareTo(object obj)
        {
            if (!(obj is Volume other))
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