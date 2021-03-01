using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Geometry;
using Apocalibs.Units.Quantities.SI;

namespace Apocalibs.Units.Quantities.Geometry
{
    public readonly struct Area : IQuantity<Area, AreaMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Area(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Area)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        public Area(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static AreaMetadata Metadata => QuantityMetadataHelper.GetMetadata<Area, AreaMetadata>();
        public static string[] Units => Metadata.Units.Keys.ToArray();

        public string Unit { get; }

        public double Value { get; }

        public static implicit operator double(Area l)
        {
            return l.Value;
        }

        public static Area operator -(Area a, Area b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Area(v, u));
        }

        public static Length operator /(Area a, Length b)
        {
            var lengthUnit = a.Unit.Replace("^2", string.Empty);
            return new Length(a.Value / b.AsUnit(lengthUnit).Value, lengthUnit);
        }

        public static double operator ^(Area l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Area operator +(Area a, Area b)
        {
            return a.Add(b, Metadata, (v, u) => new Area(v, u));
        }

        public Area AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Area(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Area AsUnit(string unit)
        {
            return this.AsUnit<Area, AreaMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Area(ov, ou, nv, nu));
        }

        public bool Equals(Area other)
        {
            if (Unit == other.Unit)
            {
                return Value.Equals(other.Value);
            }

            return Value.Equals(other.AsUnit(Unit));
        }

        public int CompareTo(Area other)
        {
            if (Unit == other.Unit)
            {
                return Value.CompareTo(other.Value);
            }

            return Value.CompareTo(other.AsUnit(Unit));
        }

        public int CompareTo(object obj)
        {
            if (!(obj is Area other))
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