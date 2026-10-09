using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Thermal insulance is the temperature difference required to drive one unit of heat flux.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ThermalInsulance : IQuantity<ThermalInsulance, double, ThermalInsulanceUnit>,
        IDivisionOperators<ThermalInsulance, Length, ThermalResistivity>,
        IMultiplyOperators<ThermalInsulance, HeatFlux, TemperatureDifference>
    {

        /// <summary>
        /// Multiplies a thermal insulance by a heat flux resulting in temperature difference (dT = R*q).
        /// </summary>
        public static TemperatureDifference operator *(ThermalInsulance left, HeatFlux right)
        {
            return TemperatureDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a heat flux by a thermal insulance resulting in temperature difference (dT = q*R).
        /// </summary>
        public static TemperatureDifference operator *(HeatFlux left, ThermalInsulance right)
        {
            return TemperatureDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a thermal insulance by a thickness resulting in thermal resistivity (m^2*K/W / m = m*K/W).
        /// </summary>
        public static ThermalResistivity operator /(ThermalInsulance left, Length right)
        {
            return ThermalResistivity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ThermalResistivityUnit.BaseUnit);
        }
    }
}
