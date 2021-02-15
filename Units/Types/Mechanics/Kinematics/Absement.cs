using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata.Mechanics.Kinematics;

namespace Apocalibs.Units.Types.Mechanics.Kinematics
{
    public readonly struct Absement : IValueWithUnit<Absement, AbsementMetadata>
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

        static Absement()
        {
            Metadata = new AbsementMetadata();
        }

        public Absement(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static AbsementMetadata Metadata { get; }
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
            return new Absement(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Absement AsUnit(string unit)
        {
            return this.AsUnit<Absement, AbsementMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Absement(ov, ou, nv, nu));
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
