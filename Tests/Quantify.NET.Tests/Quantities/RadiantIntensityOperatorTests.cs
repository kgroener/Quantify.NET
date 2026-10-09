using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // P = I*Omega (W/sr * sr = W); CIE S 017 / BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class RadiantIntensityOperatorTests
    {
        [Test]
        public void RadiantIntensity_MultipliedBySolidAngle_IsPower()
        {
            var left = new RadiantIntensity(10, RadiantIntensityUnit.BaseUnit);
            var right = new SolidAngle(2, SolidAngleUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 20, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void SolidAngle_MultipliedByRadiantIntensity_IsPower()
        {
            var left = new SolidAngle(2, SolidAngleUnit.BaseUnit);
            var right = new RadiantIntensity(10, RadiantIntensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 20, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void Power_DividedByRadiantIntensity_IsSolidAngle()
        {
            var left = new Power(20, PowerUnit.BaseUnit);
            var right = new RadiantIntensity(10, RadiantIntensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, SolidAngleUnit.BaseUnit.ToString());
        }
    }
}
