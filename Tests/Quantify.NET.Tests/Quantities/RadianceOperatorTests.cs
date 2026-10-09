using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // I = L*A (W/(sr*m^2) * m^2 = W/sr); CIE S 017 / BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class RadianceOperatorTests
    {
        [Test]
        public void Radiance_MultipliedByArea_IsRadiantIntensity()
        {
            var left = new Radiance(100, RadianceUnit.BaseUnit);
            var right = new Area(0.5, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 50, RadiantIntensityUnit.BaseUnit.ToString());
        }

        [Test]
        public void Area_MultipliedByRadiance_IsRadiantIntensity()
        {
            var left = new Area(0.5, AreaUnit.BaseUnit);
            var right = new Radiance(100, RadianceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 50, RadiantIntensityUnit.BaseUnit.ToString());
        }

        [Test]
        public void RadiantIntensity_DividedByArea_IsRadiance()
        {
            var left = new RadiantIntensity(50, RadiantIntensityUnit.BaseUnit);
            var right = new Area(0.5, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 100, RadianceUnit.BaseUnit.ToString());
        }
    }
}
