using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Energy density is the amount of energy stored in a given system or region of space per unit volume.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct EnergyDensity : IQuantity<EnergyDensity, double, EnergyDensityUnit>,
        IMultiplyOperators<EnergyDensity, Volume, Energy>
    {

        /// <summary>
        /// Multiplies an energy density by a volume resulting in energy (J/m^3 * m^3 = J).
        /// </summary>
        public static Energy operator *(EnergyDensity left, Volume right)
        {
            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume by an energy density resulting in energy (m^3 * J/m^3 = J).
        /// </summary>
        public static Energy operator *(Volume left, EnergyDensity right)
        {
            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }
    }
}
