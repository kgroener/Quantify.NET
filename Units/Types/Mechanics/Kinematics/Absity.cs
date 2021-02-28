using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Mechanics.Kinematics;
using System;
using System.Linq;

namespace Apocalibs.Units.Types.Mechanics.Kinematics
{
    public readonly struct Absity : IValueWithUnit<Absity, AbsityMetadata>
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

        static Absity()
        {
            Metadata = new AbsityMetadata();
        }

        public Absity(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static AbsityMetadata Metadata { get; }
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