using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata;

namespace Apocalibs.Units.Types
{
    public readonly struct Length : IValueWithUnit<LengthMetadata>
    {
        private readonly string _originalUnit;
        private readonly double _originalValue;

        static Length()
        {
            Metadata = new LengthMetadata();
        }

        public Length(double value, string unit) : this(value, unit, value, unit)
        {
        }

        private Length(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!Metadata.Units.ContainsKey(newUnit) && !PrefixHelper.TryGetPrefix(newUnit, Metadata, out _, out _))
            {
                throw new ArgumentException($"Unknown {nameof(Length)} unit: {newUnit}", nameof(newUnit));
            }

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }
        internal static LengthMetadata Metadata { get; }

        public static implicit operator double(Length l)
        {
            return l.Value;
        }

        public static Length operator +(Length a, Length b)
        {
            return new Length(a.Value + b.AsUnit(a.Unit), a.Unit);
        }

        public static Length operator -(Length a, Length b)
        {
            return new Length(a.Value - b.AsUnit(a.Unit), a.Unit);
        }

        public static Area operator *(Length a, Length b)
        {
            return new Area(a.Value * b.AsUnit(a.Unit).Value, $"{a.Unit}^2");
        }

        public static double operator ^(Length l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public Length AsSI()
        {
            if (!PrefixHelper.TryGetPrefix(Unit, Metadata, out var prefix, out var baseUnit))
            {
                return new Length(_originalValue, _originalUnit, Metadata.Units[Unit].ConvertToSI(Value), Metadata.SI);
            }

            var valueWithoutPrefix = Value * prefix.Factor;
            return new Length(_originalValue, _originalUnit, Metadata.Units[baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Length AsUnit(string unit)
        {
            if (string.IsNullOrWhiteSpace(unit))
            {
                throw new ArgumentNullException(nameof(unit));
            }

            if (unit == Unit)
            {
                return this;
            }

            //Prevent loss of precision, due to converting to and from SI (or other units).
            if (unit == _originalUnit)
            {
                return new Length(_originalValue, _originalUnit);
            }

            if (PrefixHelper.TryGetPrefix(unit, Metadata, out var prefix, out var baseUnit))
            {
                if (unit == baseUnit)
                {
                    return new Length(_originalValue, _originalUnit,
                        Value / prefix.Factor,
                        unit);
                }

                if (_originalUnit == baseUnit)
                {
                    return new Length(_originalValue, _originalUnit,
                        _originalValue / prefix.Factor,
                        unit);
                }

                return new Length(_originalValue, _originalUnit,
                    Metadata.Units[baseUnit].ConvertFromSI(AsSI().Value) / prefix.Factor,
                    unit);
            }

            if (!Metadata.Units.ContainsKey(unit))
            {
                throw new ArgumentException($"Unknown {nameof(Length)} unit: {unit}", nameof(unit));
            }

            return new Length(_originalValue, _originalUnit,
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