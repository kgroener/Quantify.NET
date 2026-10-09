using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // G = mu * n, unit J/mol (BIPM SI Brochure 9th ed.; IUPAC Green Book 2.11; NIST SP 811).
    public class ChemicalPotentialOperatorTests
    {
        private static ChemicalPotentialUnit KiloJoulePerMole => ChemicalPotentialUnit.CreateFrom((EnergyUnit)"kJ", (AmountOfSubstanceUnit)"mol");
        private static ChemicalPotentialUnit JoulePerMole => ChemicalPotentialUnit.CreateFrom((EnergyUnit)"J", (AmountOfSubstanceUnit)"mol");

        [Test]
        public void ChemicalPotential_MultipliedByAmountOfSubstance_IsEnergy()
        {
            var mu = new ChemicalPotential(5, JoulePerMole);
            var n = new AmountOfSubstance(3, (AmountOfSubstanceUnit)"mol");

            OperatorAssert.IsExpected(mu * n, 15, "J");
            OperatorAssert.IsExpected(n * mu, 15, "J");
        }

        [Test]
        public void ChemicalPotential_MultipliedByAmountOfSubstance_ConvertsAmountUnit()
        {
            var mu = new ChemicalPotential(2, KiloJoulePerMole);
            var n = new AmountOfSubstance(500, (AmountOfSubstanceUnit)"mmol");

            OperatorAssert.IsExpected(mu * n, 1, "kJ");
        }

        [Test]
        public void Energy_DividedByChemicalPotential_IsAmountOfSubstance()
        {
            var energy = new Energy(6000, (EnergyUnit)"J");
            var mu = new ChemicalPotential(2, KiloJoulePerMole);

            OperatorAssert.IsExpected(energy / mu, 3, "mol");
        }
    }
}
