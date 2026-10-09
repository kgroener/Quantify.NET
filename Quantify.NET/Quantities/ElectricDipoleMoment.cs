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
    /// The electric dipole moment is a measure of the separation of positive and negative electrical charges within a system: that is, a measure of the system's overall polarity.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ElectricDipoleMoment : IQuantity<ElectricDipoleMoment, double, ElectricDipoleMomentUnit>,
        IDivisionOperators<ElectricDipoleMoment, ElectricCharge, Length>,
        IDivisionOperators<ElectricDipoleMoment, Length, ElectricCharge>
    {

        /// <summary>
        /// Divides an electric dipole moment by a length resulting in electric charge (q = p/d).
        /// </summary>
        public static ElectricCharge operator /(ElectricDipoleMoment left, Length right)
        {
            return ElectricCharge.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides an electric dipole moment by an electric charge resulting in length (d = p/q).
        /// </summary>
        public static Length operator /(ElectricDipoleMoment left, ElectricCharge right)
        {
            return Length.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }
    }
}
