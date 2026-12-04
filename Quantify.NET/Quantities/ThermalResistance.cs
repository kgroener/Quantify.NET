using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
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
            if (((ICompositeUnit<TemperatureDifferenceUnit, PowerUnit>)left.Unit).TryGetComponents(out TemperatureDifferenceUnit? resultUnit, out PowerUnit? rightUnit))
            {
                return TemperatureDifference.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return TemperatureDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a heat flow rate by a thermal resistance resulting in temperature difference (dT = P*R).
        /// </summary>
        public static TemperatureDifference operator *(Power left, ThermalResistance right)
        {
            if (((ICompositeUnit<TemperatureDifferenceUnit, PowerUnit>)right.Unit).TryGetComponents(out TemperatureDifferenceUnit? resultUnit, out PowerUnit? leftUnit))
            {
                return TemperatureDifference.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return TemperatureDifference.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Thermal resistance is the temperature difference required to drive one unit of heat flow.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ThermalResistance<TValue> : IQuantity<ThermalResistance<TValue>, TValue, ThermalResistanceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a thermal resistance by a heat flow rate resulting in temperature difference (dT = R*P).
        /// </summary>
        public static TemperatureDifference<TValue> operator *(ThermalResistance<TValue> left, Power<TValue> right)
        {
            if (((ICompositeUnit<TemperatureDifferenceUnit, PowerUnit>)left.Unit).TryGetComponents(out TemperatureDifferenceUnit? resultUnit, out PowerUnit? rightUnit))
            {
                return TemperatureDifference<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return TemperatureDifference<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a heat flow rate by a thermal resistance resulting in temperature difference (dT = P*R).
        /// </summary>
        public static TemperatureDifference<TValue> operator *(Power<TValue> left, ThermalResistance<TValue> right)
        {
            if (((ICompositeUnit<TemperatureDifferenceUnit, PowerUnit>)right.Unit).TryGetComponents(out TemperatureDifferenceUnit? resultUnit, out PowerUnit? leftUnit))
            {
                return TemperatureDifference<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return TemperatureDifference<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }
    }
}
