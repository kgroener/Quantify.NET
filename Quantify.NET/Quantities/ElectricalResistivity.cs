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
    /// The electrical resistivity of an object is a measure of its opposition to the flow of electric current per unit of length.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricalResistivity : IQuantity<ElectricalResistivity, double, ElectricalResistivityUnit>,
        IDivisionOperators<ElectricalResistivity, ElectricalResistance, Length>,
        IDivisionOperators<ElectricalResistivity, Length, ElectricalResistance>
    {
        /// <summary>
        /// Divides the electrical resistivity by electrical resistance resulting in length
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Length operator /(ElectricalResistivity left, ElectricalResistance right)
        {
            if (left.Unit.TryGetComponents(out ElectricalResistanceUnit? electricalResistance, out LengthUnit? length))
            {
                right = right.ConvertTo(electricalResistance);
                return length.WithValue(left.Value / right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return LengthUnit.BaseUnit.WithValue(leftBase.Value / rightBase.Value);
        }

        /// <summary>
        /// Divides the electrical resistivity by length resulting in electrical resistance
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static ElectricalResistance operator /(ElectricalResistivity left, Length right)
        {
            if (left.Unit.TryGetComponents(out ElectricalResistanceUnit? electricalResistance, out LengthUnit? length))
            {
                right = right.ConvertTo(length);
                return electricalResistance.WithValue(left.Value / right.Value);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return ElectricalResistanceUnit.BaseUnit.WithValue(leftBase.Value / rightBase.Value);
        }
    }
}
