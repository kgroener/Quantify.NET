using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.ComponentModel.DataAnnotations;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Chemical potential is a measure of the energy that is stored in a substance due to the arrangement of its atoms or molecules.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct ChemicalPotential : IQuantity<ChemicalPotential, double, ChemicalPotentialUnit>,
        IMultiplyOperators<ChemicalPotential, AmountOfSubstance, Energy>
    {
        /// <summary>
        /// Multiplies a chemical potential by an amount of substance to get the energy.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Energy operator *(ChemicalPotential left, AmountOfSubstance right)
        {
            if (left.Unit.TryGetComponents(out EnergyUnit? energy, out AmountOfSubstanceUnit? amountOfSubstance))
            {
                right = right.ConvertTo(amountOfSubstance);
                return Energy.Of(left.Value * right.Value, energy);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Energy.Of(leftBase.Value * rightBase.Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies an amount of substance by a chemical potential to get the energy (G = mu * n).
        /// </summary>
        public static Energy operator *(AmountOfSubstance left, ChemicalPotential right) => right * left;

        /// <summary>
        /// Divides an energy by a chemical potential to get the amount of substance (n = G / mu).
        /// </summary>
        public static AmountOfSubstance operator /(Energy left, ChemicalPotential right)
        {
            if (right.Unit.TryGetComponents(out EnergyUnit? energy, out AmountOfSubstanceUnit? amountOfSubstance))
            {
                return AmountOfSubstance.Of(left.ConvertTo(energy).Value / right.Value, amountOfSubstance);
            }

            return AmountOfSubstance.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AmountOfSubstanceUnit.BaseUnit);
        }
    }
}
