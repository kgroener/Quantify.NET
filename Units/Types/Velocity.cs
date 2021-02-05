using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata;

namespace Apocalibs.Units.Types
{
    public readonly struct Velocity : IValueWithUnit<Velocity, VelocityMetadata>
    {
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;
        private readonly string _baseUnit;

        private Velocity(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Velocity)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Velocity()
        {
            Metadata = new VelocityMetadata();
        }

        public Velocity(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static VelocityMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Velocity l)
        {
            return l.Value;
        }

        public static Velocity operator -(Velocity a, Velocity b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Velocity(v, u));
        }

        public static Velocity operator +(Velocity a, Velocity b)
        {
            return a.Add(b, Metadata, (v, u) => new Velocity(v, u));
        }

        public static double operator ^(Velocity l, double p)
        {
            return Math.Pow(l.Value, p);
        }


        public static Length operator *(Velocity a, Time b)
        {
            return new Length(a.Value + b.AsUnit(a.Unit), a.Unit);
        }

        public Velocity AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Velocity(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Velocity AsUnit(string unit)
        {
            return this.AsUnit<Velocity, VelocityMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Velocity(ov, ou, nv, nu));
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
