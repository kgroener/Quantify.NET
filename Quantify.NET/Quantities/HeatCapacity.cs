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
        IMultiplyOperators<HeatCapacity, TemperatureDifference, Heat>
    {

        /// <summary>
        /// Multiplies a heat capacity by a temperature difference resulting in heat (Q = C*dT).
        /// </summary>
        public static Heat operator *(HeatCapacity left, TemperatureDifference right)
        {
            return Heat.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, HeatUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a temperature difference by a heat capacity resulting in heat (Q = dT*C).
        /// </summary>
        public static Heat operator *(TemperatureDifference left, HeatCapacity right)
        {
            return Heat.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, HeatUnit.BaseUnit);
        }
    }
}
