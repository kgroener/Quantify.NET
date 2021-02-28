using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Mechanics.Kinematics;
using System;
using System.Linq;

namespace Apocalibs.Units.Types.Mechanics.Kinematics
{
    public readonly struct Absnap : IValueWithUnit<Absnap, AbsnapMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Absnap(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Absnap)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Absnap()
        {
            Metadata = new AbsnapMetadata();
        }

        public Absnap(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static AbsnapMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Absnap l)
        {
            return l.Value;
        }

        public static Absnap operator -(Absnap a, Absnap b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Absnap(v, u));
        }

        public static double operator ^(Absnap l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Absnap operator +(Absnap a, Absnap b)
        {
            return a.Add(b, Metadata, (v, u) => new Absnap(v, u));
        }

        public Absnap AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Absnap(_originalValue, _originalUnit, Metadata.Units[_baseUnit].Value.ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Absnap AsUnit(string unit)
        {
            return this.AsUnit<Absnap, AbsnapMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Absnap(ov, ou, nv, nu));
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