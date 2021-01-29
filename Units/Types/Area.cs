using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata;

namespace Apocalibs.Units.Types
{
    public readonly struct Area : IValueWithUnit<AreaMetadata>
    {
        private static readonly AreaMetadata Metadata;
        private readonly string _originalUnit;
        private readonly double _originalValue;

        static Area()
        {
            Metadata = new AreaMetadata();
        }

        public Area(double value, string unit) : this(value, unit, value, unit)
        {
        }

        private Area(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!Metadata.Units.ContainsKey(newUnit) && !PrefixHelper.TryGetPrefix(newUnit, Metadata, out _, out _))
            {
                throw new ArgumentException($"Unknown {nameof(Area)} unit: {newUnit}", nameof(newUnit));
            }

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
            if (!PrefixHelper.TryGetPrefix(Unit, Metadata, out var prefix, out var baseUnit))
            {
                return new Area(_originalValue, _originalUnit, Metadata.Units[Unit].ConvertToSI(Value), Metadata.SI);
            }

            var valueWithoutPrefix = Value * prefix.Factor;
            return new Area(_originalValue, _originalUnit, Metadata.Units[baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Area AsUnit(string unit)
        {
            if (string.IsNullOrWhiteSpace(unit))
            {
                throw new ArgumentNullException(nameof(unit));
            }

            //Prevent loss of precision, due to converting to and from SI (or other units).
            if (unit == _originalUnit)
            {
                return new Area(_originalValue, _originalUnit);
            }

            if (PrefixHelper.TryGetPrefix(unit, Metadata, out var prefix, out var baseUnit))
            {
                if (unit == baseUnit)
                {
                    return new Area(_originalValue, _originalUnit,
                        Value / prefix.Factor,
                        unit);
                }

                if (_originalUnit == baseUnit)
                {
                    return new Area(_originalValue, _originalUnit,
                        _originalValue / prefix.Factor,
                        unit);
                }

                return new Area(_originalValue, _originalUnit,
                    Metadata.Units[baseUnit].ConvertFromSI(AsSI().Value) / prefix.Factor,
                    unit);
            }

            if (!Metadata.Units.ContainsKey(unit))
            {
                throw new ArgumentException($"Unknown {nameof(Area)} unit: {unit}", nameof(unit));
            }

            return new Area(_originalValue, _originalUnit,
                Metadata.Units[unit].ConvertFromSI(AsSI().Value),
                unit);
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