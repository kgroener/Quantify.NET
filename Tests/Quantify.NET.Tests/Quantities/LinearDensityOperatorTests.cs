using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // m = lambda*L (kg/m * m = kg); BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class LinearDensityOperatorTests
    {
        [Test]
        public void LinearDensity_MultipliedByLength_IsMass()
        {
            var left = new LinearDensity(0.5, LinearDensityUnit.BaseUnit);
            var right = new Length(4, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2, MassUnit.BaseUnit.ToString());
        }

        [Test]
        public void Length_MultipliedByLinearDensity_IsMass()
        {
            var left = new Length(4, LengthUnit.BaseUnit);
            var right = new LinearDensity(0.5, LinearDensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2, MassUnit.BaseUnit.ToString());
        }

        [Test]
        public void Mass_DividedByLength_IsLinearDensity()
        {
            var left = new Mass(2, MassUnit.BaseUnit);
            var right = new Length(4, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.5, LinearDensityUnit.BaseUnit.ToString());
        }

        [Test]
        public void Mass_DividedByLinearDensity_IsLength()
        {
            var left = new Mass(2, MassUnit.BaseUnit);
            var right = new LinearDensity(0.5, LinearDensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 4, LengthUnit.BaseUnit.ToString());
        }
    }
}
