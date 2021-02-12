using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata.Mechanics.Kinematics;

namespace Apocalibs.Units.Types.Mechanics.Kinematics
{
    public readonly struct Abseleration : IValueWithUnit<Abseleration, AbselerationMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Abseleration(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Abseleration)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Abseleration()
        {
            Metadata = new AbselerationMetadata();
        }

        public Abseleration(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static AbselerationMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Abseleration l)
        {
            return l.Value;
        }

        public static Abseleration operator -(Abseleration a, Abseleration b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Abseleration(v, u));
        }

        public static double operator ^(Abseleration l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Abseleration operator +(Abseleration a, Abseleration b)
        {
            return a.Add(b, Metadata, (v, u) => new Abseleration(v, u));
        }

        public Abseleration AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Abseleration(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Abseleration AsUnit(string unit)
        {
            return this.AsUnit<Abseleration, AbselerationMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Abseleration(ov, ou, nv, nu));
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
