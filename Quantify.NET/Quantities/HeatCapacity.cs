using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///  Heat capacity is the amount of heat energy required to change the temperature of a substance by a certain amount, typically one degree Celsius or one Kelvin.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct HeatCapacity : IQuantity<HeatCapacity, double, HeatCapacityUnit>,
        IDivisionOperators<HeatCapacity, SpecificHeatCapacity, Mass>,
        IDivisionOperators<HeatCapacity, Mass, SpecificHeatCapacity>,
        IMultiplyOperators<HeatCapacity, TemperatureDifference, Heat>
    {

        /// <summary>
        /// Multiplies a heat capacity by a temperature difference resulting in heat (Q = C*dT).
        /// </summary>
        public static Heat operator *(HeatCapacity left, TemperatureDifference right)
        {
            if (((ICompositeUnit<HeatUnit, TemperatureDifferenceUnit>)left.Unit).TryGetComponents(out HeatUnit? resultUnit, out TemperatureDifferenceUnit? rightUnit))
            {
                return Heat.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Heat.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, HeatUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a temperature difference by a heat capacity resulting in heat (Q = dT*C).
        /// </summary>
        public static Heat operator *(TemperatureDifference left, HeatCapacity right)
        {
            if (((ICompositeUnit<HeatUnit, TemperatureDifferenceUnit>)right.Unit).TryGetComponents(out HeatUnit? resultUnit, out TemperatureDifferenceUnit? leftUnit))
            {
                return Heat.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Heat.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, HeatUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a heat capacity by a mass resulting in specific heat capacity (c = C/m).
        /// </summary>
        public static SpecificHeatCapacity operator /(HeatCapacity left, Mass right)
        {
            return SpecificHeatCapacity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, SpecificHeatCapacityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a heat capacity by a specific heat capacity resulting in mass (m = C/c).
        /// </summary>
        public static Mass operator /(HeatCapacity left, SpecificHeatCapacity right)
        {
            return Mass.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }
    }

    /// <summary>
    ///  Heat capacity is the amount of heat energy required to change the temperature of a substance by a certain amount, typically one degree Celsius or one Kelvin.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct HeatCapacity<TValue> : IQuantity<HeatCapacity<TValue>, TValue, HeatCapacityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a heat capacity by a temperature difference resulting in heat (Q = C*dT).
        /// </summary>
        public static Heat<TValue> operator *(HeatCapacity<TValue> left, TemperatureDifference<TValue> right)
        {
            if (((ICompositeUnit<HeatUnit, TemperatureDifferenceUnit>)left.Unit).TryGetComponents(out HeatUnit? resultUnit, out TemperatureDifferenceUnit? rightUnit))
            {
                return Heat<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Heat<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, HeatUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a temperature difference by a heat capacity resulting in heat (Q = dT*C).
        /// </summary>
        public static Heat<TValue> operator *(TemperatureDifference<TValue> left, HeatCapacity<TValue> right)
        {
            if (((ICompositeUnit<HeatUnit, TemperatureDifferenceUnit>)right.Unit).TryGetComponents(out HeatUnit? resultUnit, out TemperatureDifferenceUnit? leftUnit))
            {
                return Heat<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Heat<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, HeatUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a heat capacity by a mass resulting in specific heat capacity (c = C/m).
        /// </summary>
        public static SpecificHeatCapacity<TValue> operator /(HeatCapacity<TValue> left, Mass<TValue> right)
        {
            return SpecificHeatCapacity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, SpecificHeatCapacityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a heat capacity by a specific heat capacity resulting in mass (m = C/c).
        /// </summary>
        public static Mass<TValue> operator /(HeatCapacity<TValue> left, SpecificHeatCapacity<TValue> right)
        {
            return Mass<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }
    }
}
