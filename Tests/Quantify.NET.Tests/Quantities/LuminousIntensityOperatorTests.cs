using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // 1 lm = 1 cd*sr; isotropic 1 cd source emits 4*pi lm; BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class LuminousIntensityOperatorTests
    {
        [Test]
        public void LuminousIntensity_MultipliedBySolidAngle_IsLuminousFlux()
        {
            var left = new LuminousIntensity(1, LuminousIntensityUnit.BaseUnit);
            var right = new SolidAngle(4 * System.Math.PI, SolidAngleUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 4 * System.Math.PI, LuminousFluxUnit.BaseUnit.ToString());
        }

        [Test]
        public void SolidAngle_MultipliedByLuminousIntensity_IsLuminousFlux()
        {
            var left = new SolidAngle(2, SolidAngleUnit.BaseUnit);
            var right = new LuminousIntensity(100, LuminousIntensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 200, LuminousFluxUnit.BaseUnit.ToString());
        }

        [Test]
        public void LuminousFlux_DividedBySolidAngle_IsLuminousIntensity()
        {
            var left = new LuminousFlux(200, LuminousFluxUnit.BaseUnit);
            var right = new SolidAngle(2, SolidAngleUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 100, LuminousIntensityUnit.BaseUnit.ToString());
        }

        [Test]
        public void LuminousFlux_DividedByLuminousIntensity_IsSolidAngle()
        {
            var left = new LuminousFlux(200, LuminousFluxUnit.BaseUnit);
            var right = new LuminousIntensity(100, LuminousIntensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, SolidAngleUnit.BaseUnit.ToString());
        }
    }
}
