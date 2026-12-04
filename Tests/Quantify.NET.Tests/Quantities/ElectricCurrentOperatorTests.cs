using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // J = I/A (A/m^2); BIPM SI Brochure 9th ed., Table 4.
    public class ElectricCurrentOperatorTests
    {
        [Test]
        public void Current_DividedByArea_IsCurrentDensity()
        {
            var left = new ElectricCurrent(10, ElectricCurrentUnit.BaseUnit);
            var right = new Area(2.5e-6, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 4e6, ElectricCurrentDensityUnit.BaseUnit.ToString());
        }
    }
}
