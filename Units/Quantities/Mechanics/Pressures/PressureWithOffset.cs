using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Mechanics.Pressures;
using Apocalibs.Units.Metadata.Mechanics.Pressures.Offsets.Contract;

namespace Apocalibs.Units.Quantities.Mechanics.Pressures
{
    public readonly struct Pressure<TOffset> : IQuantity<Pressure<TOffset>, PressureMetadata<TOffset>> where TOffset : IPressureOffset, new()
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Pressure(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Pressure<TOffset>)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Pressure()
        {
            Offset = new TOffset();
        }

        public Pressure(double value, string unit) : this(value, unit, value, unit)
        {
        }

        public Pressure(Pressure p) : this(p.Value - Offset.Value.AsUnit(p.Unit).Value, $"{p.Unit} {Offset.Postfix}")
        {
        }

        internal static PressureMetadata<TOffset> Metadata => QuantityMetadataHelper.GetMetadata<Pressure<TOffset>, PressureMetadata<TOffset>>();
        public static TOffset Offset { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Pressure<TOffset> l)
        {
            return l.Value;
        }

        public static implicit operator Pressure(Pressure<TOffset> p)
        {
            var unitWithoutPostfix = p.Unit.Replace(Offset.Postfix, string.Empty).Trim();

            return new Pressure(p.Value, unitWithoutPostfix) + Offset.Value;
        }

        public static Pressure<TOffset> operator -(Pressure<TOffset> a, Pressure b)
        {
            return new Pressure<TOffset>(((Pressure)a) -  b);
        }

        public static double operator ^(Pressure<TOffset> l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Pressure<TOffset> operator +(Pressure<TOffset> a, Pressure b)
        {
            return new Pressure<TOffset>(((Pressure)a) +  b);
        }

        public Pressure<TOffset> AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Pressure<TOffset>(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Pressure<TOffset> AsUnit(string unit)
        {
            return this.AsUnit<Pressure<TOffset>, PressureMetadata<TOffset>>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata, (ov,
                ou, nv, nu) => new Pressure<TOffset>(ov, ou, nv, nu));
        }

        public Pressure<TOffsetOther> AsUnit<TOffsetOther>(string unit) where TOffsetOther : IPressureOffset, new()
        {
            var pressureInOtherOffset = new Pressure<TOffsetOther>(this);
            return pressureInOtherOffset.AsUnit(unit);
        }

        public bool Equals(Pressure<TOffset> other)
        {
            if (Unit == other.Unit)
            {
                return Value.Equals(other.Value);
            }

            return Value.Equals(other.AsUnit(Unit));
        }

        public int CompareTo(Pressure<TOffset> other)
        {
            if (Unit == other.Unit)
            {
                return Value.CompareTo(other.Value);
            }

            return Value.CompareTo(other.AsUnit(Unit));
        }

        public int CompareTo(object obj)
        {
            if (!(obj is Pressure<TOffset> other))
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