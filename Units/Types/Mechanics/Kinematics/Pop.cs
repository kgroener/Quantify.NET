using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata.Mechanics.Kinematics;

namespace Apocalibs.Units.Types.Mechanics.Kinematics
{
    public readonly struct Pop : IValueWithUnit<Pop, PopMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        private Pop(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Pop)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Pop()
        {
            Metadata = new PopMetadata();
        }

        public Pop(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static PopMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Pop l)
        {
            return l.Value;
        }

        public static Pop operator -(Pop a, Pop b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Pop(v, u));
        }

        public static double operator ^(Pop l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Pop operator +(Pop a, Pop b)
        {
            return a.Add(b, Metadata, (v, u) => new Pop(v, u));
        }

        public Pop AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Pop(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Pop AsUnit(string unit)
        {
            return this.AsUnit<Pop, PopMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Pop(ov, ou, nv, nu));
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
