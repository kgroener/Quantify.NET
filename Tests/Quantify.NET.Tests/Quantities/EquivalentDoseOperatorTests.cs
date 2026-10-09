using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // 1 Sv = 1 J/kg (BIPM SI Brochure 9th ed., Table 4; ICRP Publication 103).
    public class EquivalentDoseOperatorTests
    {
        [Test]
        public void EquivalentDose_MultipliedByMass_IsEnergy()
        {
            var left = new EquivalentDose(0.002, EquivalentDoseUnit.BaseUnit);
            var right = new Mass(70, MassUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 0.14, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Mass_MultipliedByEquivalentDose_IsEnergy()
        {
            var left = new Mass(70, MassUnit.BaseUnit);
            var right = new EquivalentDose(0.002, EquivalentDoseUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 0.14, EnergyUnit.BaseUnit.ToString());
        }
    }
}
