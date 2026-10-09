using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // E = V/d = F/q (1 V/m = 1 N/C); BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class ElectricFieldStrengthOperatorTests
    {
        [Test]
        public void Length_MultipliedByFieldStrength_IsPotentialDifference()
        {
            var left = new Length(0.01, LengthUnit.BaseUnit);
            var right = new ElectricFieldStrength(3e6, ElectricFieldStrengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 30000, ElectricPotentialDifferenceUnit.BaseUnit.ToString());
        }

        [Test]
        public void PotentialDifference_DividedByLength_IsFieldStrength()
        {
            var left = new ElectricPotentialDifference(30000, ElectricPotentialDifferenceUnit.BaseUnit);
            var right = new Length(0.01, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 3e6, ElectricFieldStrengthUnit.BaseUnit.ToString());
        }

        [Test]
        public void PotentialDifference_DividedByFieldStrength_IsLength()
        {
            var left = new ElectricPotentialDifference(30000, ElectricPotentialDifferenceUnit.BaseUnit);
            var right = new ElectricFieldStrength(3e6, ElectricFieldStrengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.01, LengthUnit.BaseUnit.ToString());
        }

        [Test]
        public void Force_DividedByCharge_IsFieldStrength()
        {
            var left = new Force(0.01, ForceUnit.BaseUnit);
            var right = new ElectricCharge(2e-6, ElectricChargeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 5000, ElectricFieldStrengthUnit.BaseUnit.ToString());
        }

        [Test]
        public void Force_DividedByFieldStrength_IsCharge()
        {
            var left = new Force(0.01, ForceUnit.BaseUnit);
            var right = new ElectricFieldStrength(5000, ElectricFieldStrengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2e-6, ElectricChargeUnit.BaseUnit.ToString());
        }
    }
}
