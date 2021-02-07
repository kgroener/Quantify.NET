using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Apocalibs.Units.Types
{
    public readonly struct LuminousIntensity : IValueWithUnit<LuminousIntensity, LuminousIntensityMetadata>
    {
        private readonly string _baseUnit;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;

        static LuminousIntensity()
        {
            Metadata = new LuminousIntensityMetadata();
        }

        public LuminousIntensity(double value, string unit) : this(value, unit, value, unit)
        {
        }

        private LuminousIntensity(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(LuminousIntensity)} unit: {newUnit}", nameof(newUnit));
            }

            _prefixFactor = prefixFactor;
            _baseUnit = baseUnit;

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }
        internal static LuminousIntensityMetadata Metadata { get; }

        public static implicit operator double(LuminousIntensity l)
        {
            return l.Value;
        }

        public static LuminousIntensity operator -(LuminousIntensity a, LuminousIntensity b)
        {
            return a.Subtract(b, Metadata, (v, u) => new LuminousIntensity(v, u));
        }

        public static double operator ^(LuminousIntensity l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static LuminousIntensity operator +(LuminousIntensity a, LuminousIntensity b)
        {
            return a.Add(b, Metadata, (v, u) => new LuminousIntensity(v, u));
        }

        public LuminousIntensity AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new LuminousIntensity(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public LuminousIntensity AsUnit(string unit)
        {
            return this.AsUnit<LuminousIntensity, LuminousIntensityMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new LuminousIntensity(ov, ou, nv, nu));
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