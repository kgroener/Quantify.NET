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
            return TemperatureDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a length by a temperature gradient resulting in temperature difference (m * K/m = K).
        /// </summary>
        public static TemperatureDifference operator *(Length left, TemperatureGradient right)
        {
            return TemperatureDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }
    }
}
