using Quantify.NET.Quantities.Base;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///     Represents the quantity of temperature, the degree of hotness or coldness of a body or environment. The SI unit is Kelvin (K).
    /// </summary>
    [GeneratedQuantity(ParsePriority = 1)]
    public readonly partial struct Temperature : IQuantity<Temperature, double, TemperatureUnit, TemperatureDifference, TemperatureDifferenceUnit>
    {
    }

    /// <summary>
    ///     Represents the quantity of temperature, the degree of hotness or coldness of a body or environment. The SI unit is Kelvin (K).
    /// </summary>
    [GeneratedQuantity(ParsePriority = 1)]
    public readonly partial struct Temperature<TValue> : IQuantity<Temperature<TValue>, TValue, TemperatureUnit, TemperatureDifference<TValue>, TemperatureDifferenceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
    }

    /// <summary>
    ///     Represents a difference of temperature. The SI unit is Kelvin (K).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct TemperatureDifference : IQuantity<TemperatureDifference, double, TemperatureDifferenceUnit>,
        IDivisionOperators<TemperatureDifference, Power, ThermalResistance>,
        IDivisionOperators<TemperatureDifference, ThermalResistance, Power>,
        IDivisionOperators<TemperatureDifference, HeatFlux, ThermalInsulance>,
        IDivisionOperators<TemperatureDifference, ThermalInsulance, HeatFlux>,
        IDivisionOperators<TemperatureDifference, Length, TemperatureGradient>
    {

        /// <summary>
        /// Divides a temperature difference by a length resulting in temperature gradient (K/m).
        /// </summary>
        public static TemperatureGradient operator /(TemperatureDifference left, Length right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return TemperatureGradient.Of(left.Value / right.Value, TemperatureGradientUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return TemperatureGradient.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TemperatureGradientUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a temperature difference by a thermal insulance resulting in heat flux (q = dT/R).
        /// </summary>
        public static HeatFlux operator /(TemperatureDifference left, ThermalInsulance right)
        {
            return HeatFlux.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, HeatFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a temperature difference by a heat flux resulting in thermal insulance (R = dT/q).
        /// </summary>
        public static ThermalInsulance operator /(TemperatureDifference left, HeatFlux right)
        {
            return ThermalInsulance.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ThermalInsulanceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a temperature difference by a thermal resistance resulting in heat flow rate (P = dT/R).
        /// </summary>
        public static Power operator /(TemperatureDifference left, ThermalResistance right)
        {
            return Power.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a temperature difference by a heat flow rate resulting in thermal resistance (R = dT/P).
        /// </summary>
        public static ThermalResistance operator /(TemperatureDifference left, Power right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return ThermalResistance.Of(left.Value / right.Value, ThermalResistanceUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ThermalResistance.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ThermalResistanceUnit.BaseUnit);
        }
    }

    /// <summary>
    ///     Represents a difference of temperature. The SI unit is Kelvin (K).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct TemperatureDifference<TValue> : IQuantity<TemperatureDifference<TValue>, TValue, TemperatureDifferenceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Divides a temperature difference by a length resulting in temperature gradient (K/m).
        /// </summary>
        public static TemperatureGradient<TValue> operator /(TemperatureDifference<TValue> left, Length<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return TemperatureGradient<TValue>.Of(left.Value / right.Value, TemperatureGradientUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return TemperatureGradient<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TemperatureGradientUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a temperature difference by a thermal insulance resulting in heat flux (q = dT/R).
        /// </summary>
        public static HeatFlux<TValue> operator /(TemperatureDifference<TValue> left, ThermalInsulance<TValue> right)
        {
            return HeatFlux<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, HeatFluxUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a temperature difference by a heat flux resulting in thermal insulance (R = dT/q).
        /// </summary>
        public static ThermalInsulance<TValue> operator /(TemperatureDifference<TValue> left, HeatFlux<TValue> right)
        {
            return ThermalInsulance<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ThermalInsulanceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a temperature difference by a thermal resistance resulting in heat flow rate (P = dT/R).
        /// </summary>
        public static Power<TValue> operator /(TemperatureDifference<TValue> left, ThermalResistance<TValue> right)
        {
            return Power<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a temperature difference by a heat flow rate resulting in thermal resistance (R = dT/P).
        /// </summary>
        public static ThermalResistance<TValue> operator /(TemperatureDifference<TValue> left, Power<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return ThermalResistance<TValue>.Of(left.Value / right.Value, ThermalResistanceUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ThermalResistance<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ThermalResistanceUnit.BaseUnit);
        }
    }
}
