using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // I = J*A, A = I/J (A/m^2 * m^2 = A); BIPM SI Brochure 9th ed., Table 4.
    public class ElectricCurrentDensityOperatorTests
    {
        [Test]
        public void CurrentDensity_MultipliedByArea_IsCurrent()
        {
            var left = new ElectricCurrentDensity(4e6, ElectricCurrentDensityUnit.BaseUnit);
            var right = new Area(2.5e-6, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 10, ElectricCurrentUnit.BaseUnit.ToString());
        }

        [Test]
        public void Area_MultipliedByCurrentDensity_IsCurrent()
        {
            var left = new Area(2.5e-6, AreaUnit.BaseUnit);
            var right = new ElectricCurrentDensity(4e6, ElectricCurrentDensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 10, ElectricCurrentUnit.BaseUnit.ToString());
        }

        [Test]
        public void Current_DividedByCurrentDensity_IsArea()
        {
            var left = new ElectricCurrent(10, ElectricCurrentUnit.BaseUnit);
            var right = new ElectricCurrentDensity(4e6, ElectricCurrentDensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2.5e-6, AreaUnit.BaseUnit.ToString());
        }
    }
}
