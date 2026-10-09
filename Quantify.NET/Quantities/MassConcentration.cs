using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents a Mass concentration measurement, typically used to express the ratio of a solute's Mass to the
    /// total Mass of a solution.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MassConcentration : IQuantity<MassConcentration, double, MassConcentrationUnit>,
        IMultiplyOperators<MassConcentration, Mass, Mass>
    {

        /// <summary>
        /// Multiplies a mass fraction by a total mass resulting in the component mass (m_i = w_i*m).
        /// </summary>
        public static Mass operator *(MassConcentration left, Mass right)
        {
            return Mass.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }
    }
}
