using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // 1 lx = 1 lm/m^2 (BIPM SI Brochure 9th ed., Table 4).
    public class IlluminanceOperatorTests
    {
        [Test]
        public void Illuminance_MultipliedByArea_IsLuminousFlux()
        {
            var left = new Illuminance(500, IlluminanceUnit.BaseUnit);
            var right = new Area(2, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1000, LuminousFluxUnit.BaseUnit.ToString());
        }

        [Test]
        public void Area_MultipliedByIlluminance_IsLuminousFlux()
        {
            var left = new Area(2, AreaUnit.BaseUnit);
            var right = new Illuminance(500, IlluminanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1000, LuminousFluxUnit.BaseUnit.ToString());
        }

        [Test]
        public void LuminousFlux_DividedByIlluminance_IsArea()
        {
            var left = new LuminousFlux(1000, LuminousFluxUnit.BaseUnit);
            var right = new Illuminance(500, IlluminanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, AreaUnit.BaseUnit.ToString());
        }

        [Test]
        public void LuminousFlux_DividedByArea_IsIlluminance()
        {
            var left = new LuminousFlux(1000, LuminousFluxUnit.BaseUnit);
            var right = new Area(2, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 500, IlluminanceUnit.BaseUnit.ToString());
        }
    }
}
