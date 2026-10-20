using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Thermal resistivity is the reciprocal of thermal conductivity.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ThermalResistivity : IQuantity<ThermalResistivity, double, ThermalResistivityUnit>,
        IMultiplyOperators<ThermalResistivity, Length, ThermalInsulance>
    {

        /// <summary>
        /// Multiplies a thermal resistivity by a thickness resulting in thermal insulance (m*K/W * m = m^2*K/W).
        /// </summary>
        public static ThermalInsulance operator *(ThermalResistivity left, Length right)
        {
            return ThermalInsulance.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ThermalInsulanceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a thickness by a thermal resistivity resulting in thermal insulance (m * m*K/W = m^2*K/W).
        /// </summary>
        public static ThermalInsulance operator *(Length left, ThermalResistivity right)
        {
            return ThermalInsulance.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ThermalInsulanceUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Thermal resistivity is the reciprocal of thermal conductivity.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ThermalResistivity<TValue> : IQuantity<ThermalResistivity<TValue>, TValue, ThermalResistivityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a thermal resistivity by a thickness resulting in thermal insulance (m*K/W * m = m^2*K/W).
        /// </summary>
        public static ThermalInsulance<TValue> operator *(ThermalResistivity<TValue> left, Length<TValue> right)
        {
            return ThermalInsulance<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ThermalInsulanceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a thickness by a thermal resistivity resulting in thermal insulance (m * m*K/W = m^2*K/W).
        /// </summary>
        public static ThermalInsulance<TValue> operator *(Length<TValue> left, ThermalResistivity<TValue> right)
        {
            return ThermalInsulance<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ThermalInsulanceUnit.BaseUnit);
        }
    }
}
