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
        IMultiplyOperators<ElectricalResistance, ElectricCurrent, ElectricPotentialDifference>,
        IDivisionOperators<ElectricalResistance, ElectricPotentialDifference, ElectricCurrent>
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

            return ElectricPotentialDifferenceUnit.BaseUnit.WithValue(leftBase.Value * rightBase.Value);
        }

        /// <summary>
        /// Divides the electrical resistance by electric potential difference resulting in electric current
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCurrent operator /(ElectricalResistance left, ElectricPotentialDifference right)
        {
            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricCurrentUnit.BaseUnit.WithValue(leftBase.Value / rightBase.Value);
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
            return ElectricalConductanceUnit.BaseUnit.WithValue(left / baseRight.Value);
        }
    }
}
