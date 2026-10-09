using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Ampere circuital law I = H*L (A/m * m = A); BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class MagneticFieldStrengthOperatorTests
    {
        [Test]
        public void FieldStrength_MultipliedByLength_IsCurrent()
        {
            var left = new MagneticFieldStrength(100, MagneticFieldStrengthUnit.BaseUnit);
            var right = new Length(0.5, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 50, ElectricCurrentUnit.BaseUnit.ToString());
        }

        [Test]
        public void Length_MultipliedByFieldStrength_IsCurrent()
        {
            var left = new Length(0.5, LengthUnit.BaseUnit);
            var right = new MagneticFieldStrength(100, MagneticFieldStrengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 50, ElectricCurrentUnit.BaseUnit.ToString());
        }

        [Test]
        public void Current_DividedByLength_IsFieldStrength()
        {
            var left = new ElectricCurrent(50, ElectricCurrentUnit.BaseUnit);
            var right = new Length(0.5, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 100, MagneticFieldStrengthUnit.BaseUnit.ToString());
        }
    }
}
