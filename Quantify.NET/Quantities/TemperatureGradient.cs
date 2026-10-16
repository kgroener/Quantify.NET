using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Temperature gradient is the change of temperature per unit of length.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct TemperatureGradient : IQuantity<TemperatureGradient, double, TemperatureGradientUnit>,
        IMultiplyOperators<TemperatureGradient, Length, TemperatureDifference>
    {

        /// <summary>
        /// Multiplies a temperature gradient by a length resulting in temperature difference (K/m * m = K).
        /// </summary>
        public static TemperatureDifference operator *(TemperatureGradient left, Length right)
        {
            if (((ICompositeUnit<TemperatureDifferenceUnit, LengthUnit>)left.Unit).TryGetComponents(out TemperatureDifferenceUnit? resultUnit, out LengthUnit? rightUnit))
            {
                return TemperatureDifference.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return TemperatureDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length by a temperature gradient resulting in temperature difference (m * K/m = K).
        /// </summary>
        public static TemperatureDifference operator *(Length left, TemperatureGradient right)
        {
            if (((ICompositeUnit<TemperatureDifferenceUnit, LengthUnit>)right.Unit).TryGetComponents(out TemperatureDifferenceUnit? resultUnit, out LengthUnit? leftUnit))
            {
                return TemperatureDifference.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return TemperatureDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Temperature gradient is the change of temperature per unit of length.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct TemperatureGradient<TValue> : IQuantity<TemperatureGradient<TValue>, TValue, TemperatureGradientUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a temperature gradient by a length resulting in temperature difference (K/m * m = K).
        /// </summary>
        public static TemperatureDifference<TValue> operator *(TemperatureGradient<TValue> left, Length<TValue> right)
        {
            if (((ICompositeUnit<TemperatureDifferenceUnit, LengthUnit>)left.Unit).TryGetComponents(out TemperatureDifferenceUnit? resultUnit, out LengthUnit? rightUnit))
            {
                return TemperatureDifference<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return TemperatureDifference<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length by a temperature gradient resulting in temperature difference (m * K/m = K).
        /// </summary>
        public static TemperatureDifference<TValue> operator *(Length<TValue> left, TemperatureGradient<TValue> right)
        {
            if (((ICompositeUnit<TemperatureDifferenceUnit, LengthUnit>)right.Unit).TryGetComponents(out TemperatureDifferenceUnit? resultUnit, out LengthUnit? leftUnit))
            {
                return TemperatureDifference<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return TemperatureDifference<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }
    }
}
