using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata.Mechanics.Kinematics;

namespace Apocalibs.Units.Types.Mechanics.Kinematics
{
    public readonly struct Snap : IValueWithUnit<Snap, SnapMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Snap(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Snap)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Snap()
        {
            Metadata = new SnapMetadata();
        }

        public Snap(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static SnapMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Snap l)
        {
            return l.Value;
        }

        public static Snap operator -(Snap a, Snap b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Snap(v, u));
        }

        public static double operator ^(Snap l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Snap operator +(Snap a, Snap b)
        {
            return a.Add(b, Metadata, (v, u) => new Snap(v, u));
        }

        public Snap AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Snap(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Snap AsUnit(string unit)
        {
            return this.AsUnit<Snap, SnapMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Snap(ov, ou, nv, nu));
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
