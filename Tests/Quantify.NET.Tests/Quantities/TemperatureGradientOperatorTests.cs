using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // dT = gradT*L (K/m * m = K); BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class TemperatureGradientOperatorTests
    {
        [Test]
        public void Gradient_MultipliedByLength_IsTemperatureDifference()
        {
            var left = new TemperatureGradient(25, TemperatureGradientUnit.BaseUnit);
            var right = new Length(0.2, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 5, TemperatureDifferenceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Length_MultipliedByGradient_IsTemperatureDifference()
        {
            var left = new Length(0.2, LengthUnit.BaseUnit);
            var right = new TemperatureGradient(25, TemperatureGradientUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 5, TemperatureDifferenceUnit.BaseUnit.ToString());
        }

        [Test]
        public void TemperatureDifference_DividedByLength_IsGradient()
        {
            var left = new TemperatureDifference(5, TemperatureDifferenceUnit.BaseUnit);
            var right = new Length(0.2, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 25, TemperatureGradientUnit.BaseUnit.ToString());
        }
    }
}
