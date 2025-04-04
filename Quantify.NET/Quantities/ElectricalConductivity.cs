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
    /// The electrical conductance of an object is a measure of its ability to conduct an electric current per unit of length.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricalConductivity : IQuantity<ElectricalConductivity, double, ElectricalConductivityUnit>,
        IMultiplyOperators<ElectricalConductivity, Length, ElectricalConductance>
    {
        /// <summary>
        /// Multiplies the electrical conductivity by length resulting in electrical conductance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricalConductance operator *(ElectricalConductivity left, Length right)
        {
            if (left.Unit.TryGetComponents(out ElectricalConductanceUnit? electricalConductance, out LengthUnit? length))
            {
                right = right.ConvertTo(length);
                return ElectricalConductance.Of(left.Value * right.Value, electricalConductance);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricalConductance.Of(leftBase.Value * rightBase.Value, ElectricalConductanceUnit.BaseUnit);
        }
    }
}
