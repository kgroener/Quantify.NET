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
    /// The electrical conductance of an object is a measure of its ability to conduct an electric current.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricalConductance : IQuantity<ElectricalConductance, double, ElectricalConductanceUnit>,
        IDivisionOperators<ElectricalConductance, ElectricCurrent, ElectricPotentialDifference>,
        IMultiplyOperators<ElectricalConductance, ElectricPotentialDifference, ElectricCurrent>
    {
        /// <summary>
        /// Divides the electrical conductance by electric current resulting in electric potential difference
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricCurrent operator *(ElectricalConductance left, ElectricPotentialDifference right)
        {
            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return ElectricCurrentUnit.BaseUnit.WithValue(baseLeft.Value * baseRight.Value);
        }

        /// <summary>
        /// Divides the electrical conductance by electric potential difference resulting in electric current
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricPotentialDifference operator /(ElectricalConductance left, ElectricCurrent right)
        {
            var baseLeft = left.ConvertToBaseUnit();
            var baseRight = right.ConvertToBaseUnit();

            return ElectricPotentialDifferenceUnit.BaseUnit.WithValue(baseLeft.Value / baseRight.Value);
        }

        /// <summary>
        /// Inverses the electrical conductance resulting in electrical resistance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public static ElectricalResistance operator /(double left, ElectricalConductance right)
        {
            var baseRight = right.ConvertToBaseUnit();

            return ElectricalResistanceUnit.BaseUnit.WithValue(left / baseRight.Value);
        }
    }
}
