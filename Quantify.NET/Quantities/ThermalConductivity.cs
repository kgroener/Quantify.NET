using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Thermal conductivity is the ability of a material to conduct heat.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ThermalConductivity : IQuantity<ThermalConductivity, double, ThermalConductivityUnit>,
        IMultiplyOperators<ThermalConductivity, TemperatureGradient, HeatFlux>
    {

        /// <summary>
        /// Multiplies a thermal conductivity by a temperature gradient resulting in heat flux magnitude (Fourier law, q = k*gradT).
        /// </summary>
        public static HeatFlux operator *(ThermalConductivity left, TemperatureGradient right)
        {
            return HeatFlux.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, HeatFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a temperature gradient by a thermal conductivity resulting in heat flux magnitude (Fourier law, q = gradT*k).
        /// </summary>
        public static HeatFlux operator *(TemperatureGradient left, ThermalConductivity right)
        {
            return HeatFlux.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, HeatFluxUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Thermal conductivity is the ability of a material to conduct heat.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ThermalConductivity<TValue> : IQuantity<ThermalConductivity<TValue>, TValue, ThermalConductivityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a thermal conductivity by a temperature gradient resulting in heat flux magnitude (Fourier law, q = k*gradT).
        /// </summary>
        public static HeatFlux<TValue> operator *(ThermalConductivity<TValue> left, TemperatureGradient<TValue> right)
        {
            return HeatFlux<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, HeatFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a temperature gradient by a thermal conductivity resulting in heat flux magnitude (Fourier law, q = gradT*k).
        /// </summary>
        public static HeatFlux<TValue> operator *(TemperatureGradient<TValue> left, ThermalConductivity<TValue> right)
        {
            return HeatFlux<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, HeatFluxUnit.BaseUnit);
        }
    }
}
