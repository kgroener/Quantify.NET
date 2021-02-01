using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Types.Metadata;
using System;
using System.Linq;

namespace Apocalibs.Units.Types
{
    public readonly struct Time : IValueWithUnit<TimeMetadata>
    {
        private readonly string _originalUnit;
        private readonly double _originalValue;

        private Time(double originalValue, string originalUnit, double newValue, string newUnit)
        {
            if (!Metadata.Units.ContainsKey(newUnit) && !PrefixHelper.TryGetPrefix(newUnit, Metadata, out _, out _))
            {
                throw new ArgumentException($"Unknown {nameof(Time)} unit: {newUnit}", nameof(newUnit));
            }

            _originalValue = originalValue;
            _originalUnit = originalUnit;
            Value = newValue;
            Unit = newUnit;
        }

        static Time()
        {
            Metadata = new TimeMetadata();
        }

        public Time(double value, string unit) : this(value, unit, value, unit)
        {
        }

        internal static TimeMetadata Metadata { get; }
        public static string[] Units => Metadata.Units.Keys.ToArray();
        public string Unit { get; }
        public double Value { get; }

        public static implicit operator double(Time l)
        {
            return l.Value;
        }

        public static Time operator -(Time a, Time b)
        {
            return new Time(a.Value - b.AsUnit(a.Unit), a.Unit);
        }

        public static double operator ^(Time l, double p)
        {
            return Math.Pow(l.Value, p);
        }

        public static Time operator +(Time a, Time b)
        {
            return new Time(a.Value + b.AsUnit(a.Unit), a.Unit);
        }

        //public static [Unit] operator *(Time a, Time b)
        //{
        //    return new [Unit](a.Value * b.AsUnit(a.Unit).Value, $"{a.Unit}^2");
        //}
        public Time AsSI()
        {
            if (!PrefixHelper.TryGetPrefix(Unit, Metadata, out var prefix, out var baseUnit))
            {
                return new Time(_originalValue, _originalUnit, Metadata.Units[Unit].ConvertToSI(Value), Metadata.SI);
            }

            var valueWithoutPrefix = Value * prefix.Factor;
            return new Time(_originalValue, _originalUnit, Metadata.Units[baseUnit].ConvertToSI(valueWithoutPrefix), Metadata.SI);
        }

        public Time AsUnit(string unit)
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
                return new Time(_originalValue, _originalUnit);
            }

            if (PrefixHelper.TryGetPrefix(unit, Metadata, out var prefix, out var baseUnit))
            {
                if (unit == baseUnit)
                {
                    return new Time(_originalValue, _originalUnit,
                        Value / prefix.Factor,
                        unit);
                }

                if (_originalUnit == baseUnit)
                {
                    return new Time(_originalValue, _originalUnit,
                        _originalValue / prefix.Factor,
                        unit);
                }

                return new Time(_originalValue, _originalUnit,
                    Metadata.Units[baseUnit].ConvertFromSI(AsSI().Value) / prefix.Factor,
                    unit);
            }

            if (!Metadata.Units.ContainsKey(unit))
            {
                throw new ArgumentException($"Unknown {nameof(Time)} unit: {unit}", nameof(unit));
            }

            return new Time(_originalValue, _originalUnit,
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