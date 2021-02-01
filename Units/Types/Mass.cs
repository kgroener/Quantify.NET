using System;
using System.Linq;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata;

namespace Apocalibs.Units.Types
{
    public readonly struct Mass : IValueWithUnit<MassMetadata>
    {
        private readonly string _originalUnit;
        private readonly double _originalValue;

        static Mass()
        {
            Metadata = new MassMetadata();
        }

        public Mass(double value, string unit) : this(value, unit, value, unit)
        {
        }

        private Mass(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!Metadata.Units.ContainsKey(newUnit) && !PrefixHelper.TryGetPrefix(newUnit, Metadata, out _, out _))
            {
                throw new ArgumentException($"Unknown {nameof(Mass)} unit: {newUnit}", nameof(newUnit));
            }

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }
        internal static MassMetadata Metadata { get; }

        public static implicit operator double(Mass l)
        {
            return l.Value;
        }

        public static Mass operator +(Mass a, Mass b)
        {
            return new Mass(a.Value + b.AsUnit(a.Unit), a.Unit);
        }

        public static Mass operator -(Mass a, Mass b)
        {
            return new Mass(a.Value - b.AsUnit(a.Unit), a.Unit);
        }

        public static double operator ^(Mass l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public Mass AsSI()
        {
            if (!PrefixHelper.TryGetPrefix(Unit, Metadata, out var prefix, out var baseUnit))
            {
                return new Mass(_originalValue, _originalUnit, Metadata.Units[Unit].ConvertToSI(Value), Metadata.SI);
            }

            var valueWithoutPrefix = Value * prefix.Factor;
            return new Mass(_originalValue, _originalUnit, Metadata.Units[baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Mass AsUnit(string unit)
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
                return new Mass(_originalValue, _originalUnit);
            }

            if (PrefixHelper.TryGetPrefix(unit, Metadata, out var prefix, out var baseUnit))
            {
                if (unit == baseUnit)
                {
                    return new Mass(_originalValue, _originalUnit,
                        Value / prefix.Factor,
                        unit);
                }

                if (_originalUnit == baseUnit)
                {
                    return new Mass(_originalValue, _originalUnit,
                        _originalValue / prefix.Factor,
                        unit);
                }

                return new Mass(_originalValue, _originalUnit,
                    Metadata.Units[baseUnit].ConvertFromSI(AsSI().Value) / prefix.Factor,
                    unit);
            }

            if (!Metadata.Units.ContainsKey(unit))
            {
                throw new ArgumentException($"Unknown {nameof(Mass)} unit: {unit}", nameof(unit));
            }

            return new Mass(_originalValue, _originalUnit,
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
