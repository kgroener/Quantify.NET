using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata.Mechanics.Kinematics;

namespace Apocalibs.Units.Types.Mechanics.Kinematics
{
    public readonly struct Abserk : IValueWithUnit<Abserk, AbserkMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Abserk(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Abserk)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Abserk()
        {
            Metadata = new AbserkMetadata();
        }

        public Abserk(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static AbserkMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Abserk l)
        {
            return l.Value;
        }

        public static Abserk operator -(Abserk a, Abserk b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Abserk(v, u));
        }

        public static double operator ^(Abserk l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Abserk operator +(Abserk a, Abserk b)
        {
            return a.Add(b, Metadata, (v, u) => new Abserk(v, u));
        }

        public Abserk AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Abserk(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Abserk AsUnit(string unit)
        {
            return this.AsUnit<Abserk, AbserkMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Abserk(ov, ou, nv, nu));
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
