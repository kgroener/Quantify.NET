using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Molar concentration (also called amount concentration) is the amount of substance per unit volume.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MolarConcentration : IQuantity<MolarConcentration, double, MolarConcentrationUnit>,
        IDivisionOperators<MolarConcentration, Time, ReactionRate>,
        IMultiplyOperators<MolarConcentration, Volume, AmountOfSubstance>
    {

        /// <summary>
        /// Multiplies a molar concentration by a volume resulting in amount of substance (n = c*V).
        /// </summary>
        public static AmountOfSubstance operator *(MolarConcentration left, Volume right)
        {
            return AmountOfSubstance.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, AmountOfSubstanceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume by a molar concentration resulting in amount of substance (n = V*c).
        /// </summary>
        public static AmountOfSubstance operator *(Volume left, MolarConcentration right)
        {
            return AmountOfSubstance.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, AmountOfSubstanceUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a molar concentration by a time resulting in reaction rate (mol/(m^3*s)).
        /// </summary>
        public static ReactionRate operator /(MolarConcentration left, Time right)
        {
            return ReactionRate.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ReactionRateUnit.BaseUnit);
        }
    }
}