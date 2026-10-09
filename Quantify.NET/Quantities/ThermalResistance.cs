using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Thermal resistance is the temperature difference required to drive one unit of heat flow.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ThermalResistance : IQuantity<ThermalResistance, double, ThermalResistanceUnit>,
        IMultiplyOperators<ThermalResistance, Power, TemperatureDifference>
    {

        /// <summary>
        /// Multiplies a thermal resistance by a heat flow rate resulting in temperature difference (dT = R*P).
        /// </summary>
        public static TemperatureDifference operator *(ThermalResistance left, Power right)
        {
            return TemperatureDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a heat flow rate by a thermal resistance resulting in temperature difference (dT = P*R).
        /// </summary>
        public static TemperatureDifference operator *(Power left, ThermalResistance right)
        {
            return TemperatureDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }
    }
}
