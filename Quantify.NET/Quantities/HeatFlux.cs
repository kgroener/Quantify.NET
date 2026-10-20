using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///   The heat flux is the rate of heat energy transfer through a surface per unit area.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct HeatFlux : IQuantity<HeatFlux, double, HeatFluxUnit>,
        IDivisionOperators<HeatFlux, ThermalConductivity, TemperatureGradient>,
        IDivisionOperators<HeatFlux, TemperatureGradient, ThermalConductivity>,
        IMultiplyOperators<HeatFlux, Area, Power>
    {

        /// <summary>
        /// Multiplies a heat flux by an area resulting in heat flow rate (P = q*A).
        /// </summary>
        public static Power operator *(HeatFlux left, Area right)
        {
            if (((ICompositeUnit<PowerUnit, AreaUnit>)left.Unit).TryGetComponents(out PowerUnit? resultUnit, out AreaUnit? rightUnit))
            {
                return Power.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Power.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by a heat flux resulting in heat flow rate (P = A*q).
        /// </summary>
        public static Power operator *(Area left, HeatFlux right)
        {
            if (((ICompositeUnit<PowerUnit, AreaUnit>)right.Unit).TryGetComponents(out PowerUnit? resultUnit, out AreaUnit? leftUnit))
            {
                return Power.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Power.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a heat flow rate by a heat flux resulting in area (A = P/q).
        /// </summary>
        public static Area operator /(Power left, HeatFlux right)
        {
            return Area.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a heat flux by a temperature gradient resulting in thermal conductivity (k = q/gradT).
        /// </summary>
        public static ThermalConductivity operator /(HeatFlux left, TemperatureGradient right)
        {
            return ThermalConductivity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ThermalConductivityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a heat flux by a thermal conductivity resulting in temperature gradient (gradT = q/k).
        /// </summary>
        public static TemperatureGradient operator /(HeatFlux left, ThermalConductivity right)
        {
            return TemperatureGradient.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TemperatureGradientUnit.BaseUnit);
        }
    }

    /// <summary>
    ///   The heat flux is the rate of heat energy transfer through a surface per unit area.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct HeatFlux<TValue> : IQuantity<HeatFlux<TValue>, TValue, HeatFluxUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a heat flux by an area resulting in heat flow rate (P = q*A).
        /// </summary>
        public static Power<TValue> operator *(HeatFlux<TValue> left, Area<TValue> right)
        {
            if (((ICompositeUnit<PowerUnit, AreaUnit>)left.Unit).TryGetComponents(out PowerUnit? resultUnit, out AreaUnit? rightUnit))
            {
                return Power<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Power<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an area by a heat flux resulting in heat flow rate (P = A*q).
        /// </summary>
        public static Power<TValue> operator *(Area<TValue> left, HeatFlux<TValue> right)
        {
            if (((ICompositeUnit<PowerUnit, AreaUnit>)right.Unit).TryGetComponents(out PowerUnit? resultUnit, out AreaUnit? leftUnit))
            {
                return Power<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Power<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a heat flow rate by a heat flux resulting in area (A = P/q).
        /// </summary>
        public static Area<TValue> operator /(Power<TValue> left, HeatFlux<TValue> right)
        {
            return Area<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a heat flux by a temperature gradient resulting in thermal conductivity (k = q/gradT).
        /// </summary>
        public static ThermalConductivity<TValue> operator /(HeatFlux<TValue> left, TemperatureGradient<TValue> right)
        {
            return ThermalConductivity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ThermalConductivityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a heat flux by a thermal conductivity resulting in temperature gradient (gradT = q/k).
        /// </summary>
        public static TemperatureGradient<TValue> operator /(HeatFlux<TValue> left, ThermalConductivity<TValue> right)
        {
            return TemperatureGradient<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TemperatureGradientUnit.BaseUnit);
        }
    }
}
