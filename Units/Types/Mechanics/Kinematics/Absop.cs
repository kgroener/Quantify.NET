using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata.Mechanics.Kinematics;

namespace Apocalibs.Units.Types.Mechanics.Kinematics
{
    public readonly struct Absop : IValueWithUnit<Absop, AbsopMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Absop(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Absop)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Absop()
        {
            Metadata = new AbsopMetadata();
        }

        public Absop(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static AbsopMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Absop l)
        {
            return l.Value;
        }

        public static Absop operator -(Absop a, Absop b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Absop(v, u));
        }

        public static double operator ^(Absop l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Absop operator +(Absop a, Absop b)
        {
            return a.Add(b, Metadata, (v, u) => new Absop(v, u));
        }

        public Absop AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Absop(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Absop AsUnit(string unit)
        {
            return this.AsUnit<Absop, AbsopMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Absop(ov, ou, nv, nu));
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
