using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents a quantity of information rate.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct InformationRate : IQuantity<InformationRate, double, InformationRateUnit>,
        IMultiplyOperators<InformationRate, Time, Information>
    {
        /// <summary>
        /// Multiplies an information rate by a time resulting in an amount of information (I = R*t).
        /// </summary>
        public static Information operator *(InformationRate left, Time right)
        {
            if (left.Unit.TryGetComponents(out InformationUnit? informationUnit, out TimeUnit? timeUnit))
            {
                return Information.Of(left.Value * right.ConvertTo(timeUnit).Value, informationUnit);
            }

            return Information.Of(left.ConvertTo(InformationRateUnit.SIBaseUnit).Value * right.ConvertToBaseUnit().Value, InformationUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by an information rate resulting in an amount of information (I = t*R).
        /// </summary>
        public static Information operator *(Time left, InformationRate right)
        {
            if (right.Unit.TryGetComponents(out InformationUnit? informationUnit, out TimeUnit? timeUnit))
            {
                return Information.Of(left.ConvertTo(timeUnit).Value * right.Value, informationUnit);
            }

            return Information.Of(left.ConvertToBaseUnit().Value * right.ConvertTo(InformationRateUnit.SIBaseUnit).Value, InformationUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Represents a quantity of information rate.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct InformationRate<TValue> : IQuantity<InformationRate<TValue>, TValue, InformationRateUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies an information rate by a time resulting in an amount of information (I = R*t).
        /// </summary>
        public static Information<TValue> operator *(InformationRate<TValue> left, Time<TValue> right)
        {
            if (left.Unit.TryGetComponents(out InformationUnit? informationUnit, out TimeUnit? timeUnit))
            {
                return Information<TValue>.Of(left.Value * right.ConvertTo(timeUnit).Value, informationUnit);
            }

            return Information<TValue>.Of(left.ConvertTo(InformationRateUnit.SIBaseUnit).Value * right.ConvertToBaseUnit().Value, InformationUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by an information rate resulting in an amount of information (I = t*R).
        /// </summary>
        public static Information<TValue> operator *(Time<TValue> left, InformationRate<TValue> right)
        {
            if (right.Unit.TryGetComponents(out InformationUnit? informationUnit, out TimeUnit? timeUnit))
            {
                return Information<TValue>.Of(left.ConvertTo(timeUnit).Value * right.Value, informationUnit);
            }

            return Information<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertTo(InformationRateUnit.SIBaseUnit).Value, InformationUnit.BaseUnit);
        }
    }
}
