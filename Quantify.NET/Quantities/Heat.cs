using Quantify.NET.Quantities.Base;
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
    ///   Heat is a form of energy that is transferred between systems or objects with different temperatures (or energy states) and is often referred to as thermal energy.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Heat : IQuantity<Heat, double, HeatUnit>,
        IDivisionOperators<Heat, Time, Power>,
        IDivisionOperators<Heat, HeatCapacity, TemperatureDifference>,
        IDivisionOperators<Heat, TemperatureDifference, HeatCapacity>
    {

        /// <summary>
        /// Divides heat by a temperature difference resulting in heat capacity (C = Q/dT).
        /// </summary>
        public static HeatCapacity operator /(Heat left, TemperatureDifference right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return HeatCapacity.Of(left.Value / right.Value, HeatCapacityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return HeatCapacity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, HeatCapacityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides heat by a heat capacity resulting in temperature difference (dT = Q/C).
        /// </summary>
        public static TemperatureDifference operator /(Heat left, HeatCapacity right)
        {
            return TemperatureDifference.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides heat by a time resulting in heat flow rate (P = Q/t).
        /// </summary>
        public static Power operator /(Heat left, Time right)
        {
            return Power.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }
    }

    /// <summary>
    ///   Heat is a form of energy that is transferred between systems or objects with different temperatures (or energy states) and is often referred to as thermal energy.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Heat<TValue> : IQuantity<Heat<TValue>, TValue, HeatUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Divides heat by a temperature difference resulting in heat capacity (C = Q/dT).
        /// </summary>
        public static HeatCapacity<TValue> operator /(Heat<TValue> left, TemperatureDifference<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return HeatCapacity<TValue>.Of(left.Value / right.Value, HeatCapacityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return HeatCapacity<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, HeatCapacityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides heat by a heat capacity resulting in temperature difference (dT = Q/C).
        /// </summary>
        public static TemperatureDifference<TValue> operator /(Heat<TValue> left, HeatCapacity<TValue> right)
        {
            return TemperatureDifference<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TemperatureDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides heat by a time resulting in heat flow rate (P = Q/t).
        /// </summary>
        public static Power<TValue> operator /(Heat<TValue> left, Time<TValue> right)
        {
            return Power<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, PowerUnit.BaseUnit);
        }
    }
}
