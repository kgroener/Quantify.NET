using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata.Mechanics.Kinematics;

namespace Apocalibs.Units.Types.Mechanics.Kinematics
{
    public readonly struct Acceleration : IValueWithUnit<Acceleration, AccelerationMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Acceleration(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Acceleration)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Acceleration()
        {
            Metadata = new AccelerationMetadata();
        }

        public Acceleration(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static AccelerationMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Acceleration l)
        {
            return l.Value;
        }

        public static Acceleration operator -(Acceleration a, Acceleration b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Acceleration(v, u));
        }

        public static double operator ^(Acceleration l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Acceleration operator +(Acceleration a, Acceleration b)
        {
            return a.Add(b, Metadata, (v, u) => new Acceleration(v, u));
        }

        public Acceleration AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Acceleration(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Acceleration AsUnit(string unit)
        {
            return this.AsUnit<Acceleration, AccelerationMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Acceleration(ov, ou, nv, nu));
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