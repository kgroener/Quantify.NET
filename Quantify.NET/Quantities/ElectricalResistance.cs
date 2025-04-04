using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// The electrical resistance of an object is a measure of its opposition to the flow of electric current.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricalResistance : IQuantity<ElectricalResistance, double, ElectricalResistanceUnit>,
        IMultiplyOperators<ElectricalResistance, ElectricCurrent, ElectricPotentialDifference>
    {
        /// <summary>
        /// Multiplies the electrical resistance by electric current resulting in electric potential difference
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricPotentialDifference operator *(ElectricalResistance left, ElectricCurrent right)
        {
            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricPotentialDifference.Of(leftBase.Value * rightBase.Value, ElectricPotentialDifferenceUnit.BaseUnit);
        }

        /// <summary>
        /// Inverses the electrical resistance resulting in electrical conductance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricalConductance operator /(double left, ElectricalResistance right)
        {
            var baseRight = right.ConvertToBaseUnit(); 
            return ElectricalConductance.Of(left / baseRight.Value, ElectricalConductanceUnit.BaseUnit);
        }
    }
}
