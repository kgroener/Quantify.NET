using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Mechanics.Kinematics;

namespace Apocalibs.Units.Quantities.Mechanics.Kinematics
{
    public readonly struct Absement : IQuantity<Absement, AbsementMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Absement(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Absement)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        public Absement(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static AbsementMetadata Metadata => QuantityMetadataHelper.GetMetadata<Absement, AbsementMetadata>();
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Absement l)
        {
            return l.Value;
        }

        public static Absement operator -(Absement a, Absement b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Absement(v, u));
        }

        public static double operator ^(Absement l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Absement operator +(Absement a, Absement b)
        {
            return a.Add(b, Metadata, (v, u) => new Absement(v, u));
        }

        public Absement AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Absement(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Absement AsUnit(string unit)
        {
            return this.AsUnit<Absement, AbsementMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Absement(ov, ou, nv, nu));
        }

        public bool Equals(Absement other)
        {
            if (Unit == other.Unit)
            {
                return Value.Equals(other.Value);
            }

            return Value.Equals(other.AsUnit(Unit));
        }

        public int CompareTo(Absement other)
        {
            if (Unit == other.Unit)
            {
                return Value.CompareTo(other.Value);
            }

            return Value.CompareTo(other.AsUnit(Unit));
        }

        public int CompareTo(object obj)
        {
            if (!(obj is Absement other))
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