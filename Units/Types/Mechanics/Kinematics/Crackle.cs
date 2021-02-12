using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata.Mechanics.Kinematics;

namespace Apocalibs.Units.Types.Mechanics.Kinematics
{
    public readonly struct Crackle : IValueWithUnit<Crackle, CrackleMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Crackle(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Crackle)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Crackle()
        {
            Metadata = new CrackleMetadata();
        }

        public Crackle(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static CrackleMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Crackle l)
        {
            return l.Value;
        }

        public static Crackle operator -(Crackle a, Crackle b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Crackle(v, u));
        }

        public static double operator ^(Crackle l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Crackle operator +(Crackle a, Crackle b)
        {
            return a.Add(b, Metadata, (v, u) => new Crackle(v, u));
        }

        public Crackle AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Crackle(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Crackle AsUnit(string unit)
        {
            return this.AsUnit<Crackle, CrackleMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Crackle(ov, ou, nv, nu));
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
