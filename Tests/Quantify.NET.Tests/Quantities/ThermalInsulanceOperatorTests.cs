using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // dT = R*q (m^2*K/W * W/m^2 = K); ISO 6946.
    public class ThermalInsulanceOperatorTests
    {
        [Test]
        public void Insulance_MultipliedByHeatFlux_IsTemperatureDifference()
        {
            var left = new ThermalInsulance(2.5, ThermalInsulanceUnit.BaseUnit);
            var right = new HeatFlux(8, HeatFluxUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 20, TemperatureDifferenceUnit.BaseUnit.ToString());
        }

        [Test]
        public void HeatFlux_MultipliedByInsulance_IsTemperatureDifference()
        {
            var left = new HeatFlux(8, HeatFluxUnit.BaseUnit);
            var right = new ThermalInsulance(2.5, ThermalInsulanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 20, TemperatureDifferenceUnit.BaseUnit.ToString());
        }

        [Test]
        public void TemperatureDifference_DividedByInsulance_IsHeatFlux()
        {
            var left = new TemperatureDifference(20, TemperatureDifferenceUnit.BaseUnit);
            var right = new ThermalInsulance(2.5, ThermalInsulanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 8, HeatFluxUnit.BaseUnit.ToString());
        }

        [Test]
        public void TemperatureDifference_DividedByHeatFlux_IsInsulance()
        {
            var left = new TemperatureDifference(20, TemperatureDifferenceUnit.BaseUnit);
            var right = new HeatFlux(8, HeatFluxUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2.5, ThermalInsulanceUnit.BaseUnit.ToString());
        }
    }
}
