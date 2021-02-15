using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata.Mechanics.Kinematics;

namespace Apocalibs.Units.Types.Mechanics.Kinematics
{
    public readonly struct Jerk : IValueWithUnit<Jerk, JerkMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Jerk(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Jerk)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Jerk()
        {
            Metadata = new JerkMetadata();
        }

        public Jerk(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static JerkMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Jerk l)
        {
            return l.Value;
        }

        public static Jerk operator -(Jerk a, Jerk b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Jerk(v, u));
        }

        public static double operator ^(Jerk l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Jerk operator +(Jerk a, Jerk b)
        {
            return a.Add(b, Metadata, (v, u) => new Jerk(v, u));
        }

        public Jerk AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Jerk(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Jerk AsUnit(string unit)
        {
            return this.AsUnit<Jerk, JerkMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Jerk(ov, ou, nv, nu));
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
