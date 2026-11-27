using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents a quantity of information.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Information : IQuantity<Information, double, InformationUnit>,
        IDivisionOperators<Information, Time, InformationRate>,
        IDivisionOperators<Information, InformationRate, Time>
    {
        /// <summary>
        /// Divides an amount of information by a time resulting in an information rate (R = I/t).
        /// </summary>
        public static InformationRate operator /(Information left, Time right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return InformationRate.Of(left.Value / right.Value, (InformationRateUnit)InformationRateUnit.CreateFrom(left.Unit, right.Unit));
            }

            return InformationRate.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, InformationRateUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an amount of information by an information rate resulting in time (t = I/R).
        /// </summary>
        public static Time operator /(Information left, InformationRate right)
        {
            if (right.Unit.TryGetComponents(out InformationUnit? informationUnit, out TimeUnit? timeUnit))
            {
                return Time.Of(left.ConvertTo(informationUnit).Value / right.Value, timeUnit);
            }

            return Time.Of(left.ConvertToBaseUnit().Value / right.ConvertTo(InformationRateUnit.SIBaseUnit).Value, TimeUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Represents a quantity of information.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Information<TValue> : IQuantity<Information<TValue>, TValue, InformationUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides an amount of information by a time resulting in an information rate (R = I/t).
        /// </summary>
        public static InformationRate<TValue> operator /(Information<TValue> left, Time<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return InformationRate<TValue>.Of(left.Value / right.Value, (InformationRateUnit)InformationRateUnit.CreateFrom(left.Unit, right.Unit));
            }

            return InformationRate<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, InformationRateUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an amount of information by an information rate resulting in time (t = I/R).
        /// </summary>
        public static Time<TValue> operator /(Information<TValue> left, InformationRate<TValue> right)
        {
            if (right.Unit.TryGetComponents(out InformationUnit? informationUnit, out TimeUnit? timeUnit))
            {
                return Time<TValue>.Of(left.ConvertTo(informationUnit).Value / right.Value, timeUnit);
            }

            return Time<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertTo(InformationRateUnit.SIBaseUnit).Value, TimeUnit.BaseUnit);
        }
    }
}
