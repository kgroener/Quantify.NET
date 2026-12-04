using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // P = q*A (W/m^2 * m^2 = W); BIPM SI Brochure 9th ed., Table 4.
    public class HeatFluxOperatorTests
    {
        [Test]
        public void HeatFlux_MultipliedByArea_IsPower()
        {
            var left = new HeatFlux(250, HeatFluxUnit.BaseUnit);
            var right = new Area(4, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1000, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void Area_MultipliedByHeatFlux_IsPower()
        {
            var left = new Area(4, AreaUnit.BaseUnit);
            var right = new HeatFlux(250, HeatFluxUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1000, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void Power_DividedByHeatFlux_IsArea()
        {
            var left = new Power(1000, PowerUnit.BaseUnit);
            var right = new HeatFlux(250, HeatFluxUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 4, AreaUnit.BaseUnit.ToString());
        }
    }
}
