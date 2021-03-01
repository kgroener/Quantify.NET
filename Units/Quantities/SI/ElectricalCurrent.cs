using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.SI;

namespace Apocalibs.Units.Quantities.SI
{
    public readonly struct ElectricalCurrent : IQuantity<ElectricalCurrent, ElectricalCurrentMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private ElectricalCurrent(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(ElectricalCurrent)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static ElectricalCurrent()
        {
        }

        public ElectricalCurrent(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static ElectricalCurrentMetadata Metadata => QuantityMetadataHelper.GetMetadata<ElectricalCurrent, ElectricalCurrentMetadata>();
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(ElectricalCurrent l)
        {
            return l.Value;
        }

        public static ElectricalCurrent operator -(ElectricalCurrent a, ElectricalCurrent b)
        {
            return a.Subtract(b, Metadata, (v, u) => new ElectricalCurrent(v, u));
        }

        public static double operator ^(ElectricalCurrent l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static ElectricalCurrent operator +(ElectricalCurrent a, ElectricalCurrent b)
        {
            return a.Add(b, Metadata, (v, u) => new ElectricalCurrent(v, u));
        }

        public ElectricalCurrent AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new ElectricalCurrent(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public ElectricalCurrent AsUnit(string unit)
        {
            return this.AsUnit<ElectricalCurrent, ElectricalCurrentMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new ElectricalCurrent(ov, ou, nv, nu));
        }

        public bool Equals(ElectricalCurrent other)
        {
            if (Unit == other.Unit)
            {
                return Value.Equals(other.Value);
            }

            return Value.Equals(other.AsUnit(Unit));
        }

        public int CompareTo(ElectricalCurrent other)
        {
            if (Unit == other.Unit)
            {
                return Value.CompareTo(other.Value);
            }

            return Value.CompareTo(other.AsUnit(Unit));
        }

        public int CompareTo(object obj)
        {
            if (!(obj is ElectricalCurrent other))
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