using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.SI;

namespace Apocalibs.Units.Quantities.SI
{
    public readonly struct AmountOfSubstance : IQuantity<AmountOfSubstance, AmountOfSubstanceMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private AmountOfSubstance(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(AmountOfSubstance)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        public AmountOfSubstance(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static AmountOfSubstanceMetadata Metadata => QuantityMetadataHelper.GetMetadata<AmountOfSubstance, AmountOfSubstanceMetadata>();
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(AmountOfSubstance l)
        {
            return l.Value;
        }

        public static AmountOfSubstance operator -(AmountOfSubstance a, AmountOfSubstance b)
        {
            return a.Subtract(b, Metadata, (v, u) => new AmountOfSubstance(v, u));
        }

        public static double operator ^(AmountOfSubstance l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static AmountOfSubstance operator +(AmountOfSubstance a, AmountOfSubstance b)
        {
            return a.Add(b, Metadata, (v, u) => new AmountOfSubstance(v, u));
        }

        public AmountOfSubstance AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new AmountOfSubstance(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public AmountOfSubstance AsUnit(string unit)
        {
            return this.AsUnit<AmountOfSubstance, AmountOfSubstanceMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new AmountOfSubstance(ov, ou, nv, nu));
        }

        public bool Equals(AmountOfSubstance other)
        {
            if (Unit == other.Unit)
            {
                return Value.Equals(other.Value);
            }

            return Value.Equals(other.AsUnit(Unit));
        }

        public int CompareTo(AmountOfSubstance other)
        {
            if (Unit == other.Unit)
            {
                return Value.CompareTo(other.Value);
            }

            return Value.CompareTo(other.AsUnit(Unit));
        }

        public int CompareTo(object obj)
        {
            if (!(obj is AmountOfSubstance other))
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