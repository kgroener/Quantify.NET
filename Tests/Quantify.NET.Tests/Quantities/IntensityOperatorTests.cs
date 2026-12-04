using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // P = I*A; solar constant ~ 1361 W/m^2 (Kopp & Lean 2011).
    public class IntensityOperatorTests
    {
        [Test]
        public void Intensity_MultipliedByArea_IsPower()
        {
            var left = new Intensity(1361, IntensityUnit.BaseUnit);
            var right = new Area(2, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2722, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void Area_MultipliedByIntensity_IsPower()
        {
            var left = new Area(2, AreaUnit.BaseUnit);
            var right = new Intensity(1361, IntensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 2722, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void Power_DividedByIntensity_IsArea()
        {
            var left = new Power(2722, PowerUnit.BaseUnit);
            var right = new Intensity(1361, IntensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, AreaUnit.BaseUnit.ToString());
        }
    }
}
