using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // n = E/Em; water enthalpy of vaporization ~ 40.66 kJ/mol (NIST Chemistry WebBook).
    public class MolarEnergyOperatorTests
    {
        [Test]
        public void Energy_DividedByMolarEnergy_IsAmountOfSubstance()
        {
            var left = new Energy(81320, EnergyUnit.BaseUnit);
            var right = new MolarEnergy(40660, MolarEnergyUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, AmountOfSubstanceUnit.BaseUnit.ToString());
        }
    }
}
