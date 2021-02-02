using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata;

namespace Apocalibs.Units.Types
{
    public readonly struct Area : IValueWithUnit<Area, AreaMetadata>
    {
        private static readonly AreaMetadata Metadata;
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly double _prefixFactor;
        private readonly string _baseUnit;

        static Area()
        {
            Metadata = new AreaMetadata();
        }

        public Area(double value, string unit) : this(value, unit, value, unit)
        {
        }

        private Area(double originalValue, string originalUnit, double newValue, string newUnit)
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

        public static implicit operator double(Area l)
        {
            return l.Value;
        }

        public static Area operator +(Area a, Area b)
        {
            return new Area(a.Value + b.AsUnit(a.Unit), a.Unit);
        }

        public static Area operator -(Area a, Area b)
        {
            return a.Unit == b.Unit
                ? new Area(a.Value - b.Value, a.Unit)
                : new Area(a.AsSI().Value - b.AsSI().Value, Metadata.SI);
        }

        public static double operator ^(Area l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Length operator /(Area a, Length b)
        {
            var lengthUnit = a.Unit.Replace("^2", string.Empty);
            return new Length(a.Value / b.AsUnit(lengthUnit).Value, lengthUnit);
        }

        public Area AsSI()
        {
            var valueWithoutPrefix = Value * _prefixFactor;
            return new Area(_originalValue, _originalUnit, Metadata.Units[_baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Area AsUnit(string unit)
        {
            return this.AsUnit<Area, AreaMetadata>(unit, _originalValue, _originalUnit, _prefixFactor, _baseUnit, Metadata,
                (ov, ou, nv, nu) => new Area(ov, ou, nv, nu));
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