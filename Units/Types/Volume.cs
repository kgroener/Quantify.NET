using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata;
using System;
using System.Collections.Generic;
using System.Text;

namespace Apocalibs.Units.Types
{
    public readonly struct Volume : IValueWithUnit<Volume, VolumeMetadata>
    {
        private static readonly VolumeMetadata Metadata;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;
        private readonly string _baseUnit;

        static Volume()
        {
            Metadata = new VolumeMetadata();
        }

        public Volume(double value, string unit) : this(value, unit, value, unit)
        {
        }

        private Volume(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!UnitHelper.TryGetBaseUnit(newUnit, Metadata, out var prefixFactor, out var baseUnit))
            {
                throw new ArgumentException($"Unknown {nameof(Mass)} unit: {newUnit}", nameof(newUnit));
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

        public static implicit operator double(Volume l)
        {
            return l.Value;
        }

        public static Volume operator -(Volume a, Volume b)
        {
            return a.Subtract(b, Metadata, (v, u) => new Volume(v, u));
        }

        public static Volume operator +(Volume a, Volume b)
        {
            return a.Add(b, Metadata, (v, u) => new Volume(v, u));
        }

        public static double operator ^(Volume l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Length operator /(Volume a, Length b)
        {
            var lengthUnit = a.Unit.Replace("^2", string.Empty);
            return new Length(a.Value / b.AsUnit(lengthUnit).Value, lengthUnit);
        }

        public Volume AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Volume(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Volume AsUnit(string unit)
        {
            return this.AsUnit<Volume, VolumeMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Volume(ov, ou, nv, nu));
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